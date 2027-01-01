using MT.PosSystem.NLayer.Domain.Common;

namespace MT.PosSystem.NLayer.Domain.Features.ProductFeature;

public interface IProductService
{
    Task<Result<List<ProductResponse>>> GetAllAsync();
    Task<Result<ProductResponse>> GetByIdAsync(int id);
    Task<Result<List<ProductResponse>>> SearchAsync(string? keyword);
    Task<Result<ProductResponse>> CreateAsync(ProductRequest request);
    Task<Result<ProductResponse>> UpdateAsync(int id, ProductRequest request);
    Task<Result<bool>> DeleteAsync(int id);
}
