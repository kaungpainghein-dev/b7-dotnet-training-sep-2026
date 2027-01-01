using MT.PosSystem.NLayer.Domain.Common;

namespace MT.PosSystem.NLayer.Domain.Features.CategoryFeature;

public interface ICategoryService
{
    Task<Result<List<CategoryResponse>>> GetAllAsync();
    Task<Result<CategoryResponse>> GetByIdAsync(int id);
    Task<Result<CategoryResponse>> CreateAsync(CategoryRequest request);
    Task<Result<CategoryResponse>> UpdateAsync(int id, CategoryRequest request);
    Task<Result<bool>> DeleteAsync(int id);
}
