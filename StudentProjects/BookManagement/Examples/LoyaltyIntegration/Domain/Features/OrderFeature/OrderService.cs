using Book.DataAccess.AppDbContextModels;
using Book.Domain.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Book.Domain.Features.OrderFeature;

public class OrderService : IOrderService
{
    private readonly AppDbContext _db;

    public OrderService(AppDbContext db)
    {
        _db = db;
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

        // 2. Check if the book exists

        var book = await _db.TblBooks
           .AsNoTracking()
           .FirstOrDefaultAsync(x => x.BookId == request.BookId && x.DeleteFlag == false);
        if (book is null)
        {
            return Result<BuyBookResponse>.Failure("Book not found.", ResultStatus.NotFound);
        }

        // 3. Calculate total amount and save order to Tbl_Order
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

        // 4. Return clean response
        var response = new BuyBookResponse
        {
            OrderId = order.OrderId,
            OrderNo = order.OrderNo,
            CustomerId = order.CustomerId,
            BookId = book.BookId,
            BookTitle = book.Title,
            Quantity = order.Quantity,
            UnitPrice = order.UnitPrice,
            TotalAmount = order.TotalAmount
        };

        return Result<BuyBookResponse>.Success(response, "Book purchased successfully.");
    }
}
