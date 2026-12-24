using Book.DataAccess.AppDbContextModels;
using Book.Domain.Common;

namespace Book.Domain.Features.OrderFeature;

public interface IOrderService
{
    Task<Result<List<TblOrder>>> GetOrders();
    Task<Result<BuyBookResponse>> BuyBook(BuyBookRequest request);
}