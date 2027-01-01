using MT.PosSystem.NLayer.Domain.Common;

namespace MT.PosSystem.NLayer.Domain.Features.OrderFeature;

public interface IOrderService
{
    Task<Result<List<OrderResponse>>> GetAllAsync();
    Task<Result<OrderResponse>> GetByIdAsync(int id);
    Task<Result<OrderResponse>> CreateAsync(OrderRequest request);
}
