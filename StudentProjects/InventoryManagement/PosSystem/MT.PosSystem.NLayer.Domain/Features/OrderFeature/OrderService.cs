using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MT.PosSystem.NLayer.DataAccess.AppDbContextModels;
using MT.PosSystem.NLayer.Domain.Common;
using MT.PosSystem.NLayer.Domain.Features.LoyaltyFeature;

namespace MT.PosSystem.NLayer.Domain.Features.OrderFeature;

public class OrderService : IOrderService
{
    private readonly AppDbContext _db;
    private readonly ILoyaltyService _loyaltyService;
    private readonly IConfiguration _configuration;

    public OrderService(AppDbContext db, ILoyaltyService loyaltyService, IConfiguration configuration)
    {
        _db = db;
        _loyaltyService = loyaltyService;
        _configuration = configuration;
    }

    public async Task<Result<List<OrderResponse>>> GetAllAsync()
    {
        List<OrderResponse> lst = await _db.Orders
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.OrderId)
            .Select(x => new OrderResponse
            {
                OrderId = x.OrderId,
                CustomerId = x.CustomerId,
                CustomerCode = x.Customer != null ? x.Customer.CustomerCode : null,
                CustomerName = x.Customer != null ? x.Customer.FullName : null,
                OrderDate = x.OrderDate,
                TotalAmount = x.TotalAmount,
                PaymentMethod = x.PaymentMethod,
                PaidAmount = x.PaidAmount,
                ChangeAmount = x.PaidAmount - x.TotalAmount,
                Status = x.Status,
                CreatedAt = x.CreatedAt,
                Items = x.OrderDetails
                    .Where(d => !d.IsDeleted)
                    .Select(d => new OrderDetailResponse
                    {
                        OrderDetailId = d.OrderDetailId,
                        ProductId = d.ProductId,
                        ProductName = d.Product.ProductName,
                        Sku = d.Product.Sku,
                        Quantity = d.Quantity,
                        UnitPrice = d.UnitPrice,
                        SubTotal = d.SubTotal
                    }).ToList()
            })
            .ToListAsync();

        return Result<List<OrderResponse>>.Success(lst);
    }

    public async Task<Result<OrderResponse>> GetByIdAsync(int id)
    {
        OrderResponse? item = await _db.Orders
            .AsNoTracking()
            .Where(x => x.OrderId == id && !x.IsDeleted)
            .Select(x => new OrderResponse
            {
                OrderId = x.OrderId,
                CustomerId = x.CustomerId,
                CustomerCode = x.Customer != null ? x.Customer.CustomerCode : null,
                CustomerName = x.Customer != null ? x.Customer.FullName : null,
                OrderDate = x.OrderDate,
                TotalAmount = x.TotalAmount,
                PaymentMethod = x.PaymentMethod,
                PaidAmount = x.PaidAmount,
                ChangeAmount = x.PaidAmount - x.TotalAmount,
                Status = x.Status,
                CreatedAt = x.CreatedAt,
                Items = x.OrderDetails
                    .Where(d => !d.IsDeleted)
                    .Select(d => new OrderDetailResponse
                    {
                        OrderDetailId = d.OrderDetailId,
                        ProductId = d.ProductId,
                        ProductName = d.Product.ProductName,
                        Sku = d.Product.Sku,
                        Quantity = d.Quantity,
                        UnitPrice = d.UnitPrice,
                        SubTotal = d.SubTotal
                    }).ToList()
            })
            .FirstOrDefaultAsync();

        if (item == null)
        {
            return Result<OrderResponse>.Failure("Order not found.", ErrorType.NotFound);
        }

        return Result<OrderResponse>.Success(item);
    }

    public async Task<Result<OrderResponse>> CreateAsync(OrderRequest request)
    {
        if (request.Items == null || request.Items.Count == 0)
        {
            return Result<OrderResponse>.Failure("Order must contain at least one item.", ErrorType.Validation);
        }

        if (request.Items.Any(x => x.Quantity <= 0))
        {
            return Result<OrderResponse>.Failure("Item quantity must be greater than 0.", ErrorType.Validation);
        }

        var allowedMethods = new[] { "Cash", "Card", "KBZPay" };
        if (!allowedMethods.Contains(request.PaymentMethod))
        {
            return Result<OrderResponse>.Failure("PaymentMethod must be Cash, Card, or KBZPay.", ErrorType.Validation);
        }

        Customer? customer = null;
        bool isFirstOrder = false;
        if (request.CustomerId.HasValue)
        {
            customer = await _db.Customers
                .FirstOrDefaultAsync(x => x.CustomerId == request.CustomerId.Value && !x.IsDeleted);

            if (customer == null)
            {
                return Result<OrderResponse>.Failure("Customer not found.", ErrorType.NotFound);
            }

            isFirstOrder = !await _db.Orders
                .AnyAsync(x => x.CustomerId == customer.CustomerId && !x.IsDeleted);
        }

        var productIds = request.Items
            .Select(x => x.ProductId)
            .Distinct()
            .ToList();

        var products = await _db.Products
            .Where(x => productIds.Contains(x.ProductId) && !x.IsDeleted)
            .ToListAsync();

        if (products.Count != productIds.Count)
        {
            return Result<OrderResponse>.Failure("One or more products were not found.", ErrorType.NotFound);
        }

        decimal totalAmount = 0;

        foreach (var group in request.Items.GroupBy(x => x.ProductId))
        {
            var product = products.First(x => x.ProductId == group.Key);
            int totalRequestedQty = group.Sum(x => x.Quantity);

            if (product.StockQuantity < totalRequestedQty)
            {
                return Result<OrderResponse>.Failure(
                    $"Insufficient stock for '{product.ProductName}'. Available: {product.StockQuantity}.",
                    ErrorType.Validation);
            }

            totalAmount += totalRequestedQty * product.UnitPrice;
        }

        if (request.PaidAmount < totalAmount)
        {
            return Result<OrderResponse>.Failure(
                $"PaidAmount ({request.PaidAmount}) cannot be less than TotalAmount ({totalAmount}).",
                ErrorType.Validation);
        }

        using var transaction = await _db.Database.BeginTransactionAsync();

        Order order;
        try
        {
            var now = DateTime.Now;

            order = new Order
            {
                CustomerId = customer?.CustomerId,
                OrderDate = now,
                TotalAmount = totalAmount,
                PaymentMethod = request.PaymentMethod,
                PaidAmount = request.PaidAmount,
                Status = "Completed",
                IsDeleted = false,
                CreatedAt = now
            };

            await _db.Orders.AddAsync(order);
            await _db.SaveChangesAsync();

            foreach (var item in request.Items)
            {
                var product = products.First(x => x.ProductId == item.ProductId);

                var detail = new OrderDetail
                {
                    OrderId = order.OrderId,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = product.UnitPrice,
                    SubTotal = item.Quantity * product.UnitPrice,
                    IsDeleted = false,
                    CreatedAt = now
                };

                await _db.OrderDetails.AddAsync(detail);

                product.StockQuantity -= item.Quantity;
                product.UpdatedAt = now;
            }

            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }

        var orderResult = await GetByIdAsync(order.OrderId);
        var response = orderResult.Data!;

        // Award Loyalty points after local POS order is safely committed
        if (customer == null)
        {
            response.LoyaltyMessage = "Walk-in order (no customer attached for loyalty points).";
            return Result<OrderResponse>.Success(response);
        }

        var loyaltyResult = await _loyaltyService.ProcessEventAsync(new LoyaltyEventRequest
        {
            ExternalUserId = customer.CustomerCode,
            FullName = customer.FullName,
            CustomerAmount = order.TotalAmount,
            ReferenceId = $"POS-ORDER-{order.OrderId}",
            Mobile = customer.Phone,
            Email = customer.Email
        });

        if (loyaltyResult.IsSuccess && loyaltyResult.Data != null)
        {
            response.LoyaltyPointsBalance = loyaltyResult.Data.CurrentBalance;
            response.LoyaltyMessage = "Loyalty points awarded successfully.";

            if (isFirstOrder)
            {
                var firstOrderEventKey = _configuration["LoyaltyApi:FirstOrderEventKey"] ?? "FIRST_ORDER_BONUS";
                var bonusResult = await _loyaltyService.ProcessEventAsync(new LoyaltyEventRequest
                {
                    ExternalUserId = customer.CustomerCode,
                    FullName = customer.FullName,
                    EventKey = firstOrderEventKey,
                    CustomerAmount = 0,
                    ReferenceId = $"FIRST-ORDER-{customer.CustomerCode}",
                    Mobile = customer.Phone,
                    Email = customer.Email
                });
                if (bonusResult.IsSuccess && bonusResult.Data != null)
                {
                    response.LoyaltyPointsBalance = bonusResult.Data.CurrentBalance;
                    response.LoyaltyMessage = "Loyalty points + First order bonus awarded successfully.";
                }
            }
        }
        else
        {
            response.LoyaltyMessage = loyaltyResult.ErrorMessage;
        }

        return Result<OrderResponse>.Success(response);
    }
}
