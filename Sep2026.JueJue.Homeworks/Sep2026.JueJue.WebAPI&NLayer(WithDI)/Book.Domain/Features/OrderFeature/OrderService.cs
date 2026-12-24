using Book.DataAccess.AppDbContextModels;
using Book.Domain.Common;
using Book.Domain.Features.LoyaltyFeature;
using Microsoft.EntityFrameworkCore;

namespace Book.Domain.Features.OrderFeature;

public class OrderService : IOrderService
{
    private readonly AppDbContext _db;
    private readonly ILoyaltyService _loyaltyService;

    // Inject both AppDbContext (local SQL Server) and ILoyaltyService (external LoyaltyDesk API)
    public OrderService(AppDbContext db, ILoyaltyService loyaltyService)
    {
        _db = db;
        _loyaltyService = loyaltyService;
    }

    public async Task<Result<List<TblOrder>>> GetOrders()
    {
        var lst = await _db.TblOrders
            .AsNoTracking()
            .Where(x => x.DeleteFlag == false)
            .ToListAsync();

        return Result<List<TblOrder>>.Success(lst);
    }

    public async Task<Result<BuyBookResponse>> BuyBook(BuyBookRequest request)
    {
        // 1. Validate request inputs
        if (string.IsNullOrWhiteSpace(request.CustomerId))
        {
            return Result<BuyBookResponse>.Failure("CustomerId is required.", ResultStatus.ValidationError);
        }
        if (request.Quantity <= 0)
        {
            return Result<BuyBookResponse>.Failure("Quantity must be greater than 0.", ResultStatus.ValidationError);
        }

        // 2. Look up the book in BookDb (so price always comes from our database, not user input)
        var book = await _db.TblBooks
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.BookId == request.BookId && x.DeleteFlag == false);

        if (book is null)
        {
            return Result<BuyBookResponse>.Failure("Book not found.", ResultStatus.NotFound);
        }

        // 3. Calculate total amount (e.g., 50,000) and save the order in BookDb
        decimal totalAmount = book.Price * request.Quantity;
        string orderNo = $"ORD-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..4]}";

        var order = new TblOrder
        {
            OrderNo = orderNo,
            CustomerId = request.CustomerId,
            BookId = book.BookId,
            Quantity = request.Quantity,
            UnitPrice = book.Price,
            TotalAmount = totalAmount,
            OrderDate = DateTime.Now,
            DeleteFlag = false
        };

        await _db.TblOrders.AddAsync(order);
        await _db.SaveChangesAsync();

        // 4. Call LoyaltyDesk to award points (e.g., 50,000 -> 10 points based on your Ratio 5000 rule)
        var loyaltyResult = await _loyaltyService.AwardPoints(new AwardPointsRequest
        {
            ExternalUserId = request.CustomerId,
            FullName = request.FullName,
            EventKey = "PURCHASE",
            CustomerAmount = totalAmount,
            ReferenceId = orderNo // Unique OrderNo prevents duplicate points if retried
        });

        // 5. Even if LoyaltyDesk is down (loyaltyResult.IsError), the book order still succeeds!
        var response = new BuyBookResponse
        {
            OrderId = order.OrderId,
            OrderNo = order.OrderNo,
            CustomerId = order.CustomerId,
            BookId = book.BookId,
            BookTitle = book.Title,
            Quantity = order.Quantity,
            UnitPrice = order.UnitPrice,
            TotalAmount = order.TotalAmount,
            CurrentPointsBalance = loyaltyResult.IsSuccess ? loyaltyResult.Data!.CurrentBalance : null,
            LoyaltyMessage = loyaltyResult.Message
        };

        return Result<BuyBookResponse>.Success(response, "Book purchased successfully.");
    }
}