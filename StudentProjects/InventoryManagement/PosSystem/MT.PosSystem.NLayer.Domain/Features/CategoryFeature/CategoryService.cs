using Microsoft.EntityFrameworkCore;
using MT.PosSystem.NLayer.DataAccess.AppDbContextModels;
using MT.PosSystem.NLayer.Domain.Common;

namespace MT.PosSystem.NLayer.Domain.Features.CategoryFeature;

public class CategoryService : ICategoryService
{
    private readonly AppDbContext _db;

    public CategoryService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Result<List<CategoryResponse>>> GetAllAsync()
    {
        List<CategoryResponse> lst = await _db.Categories
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.CategoryId)
            .Select(x => new CategoryResponse
            {
                CategoryId = x.CategoryId,
                CategoryName = x.CategoryName,
                Description = x.Description,
                IsDeleted = x.IsDeleted,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
            })
            .ToListAsync();

        return Result<List<CategoryResponse>>.Success(lst);
    }

    public async Task<Result<CategoryResponse>> GetByIdAsync(int id)
    {
        CategoryResponse? item = await _db.Categories
            .AsNoTracking()
            .Where(x => x.CategoryId == id && !x.IsDeleted)
            .Select(x => new CategoryResponse
            {
                CategoryId = x.CategoryId,
                CategoryName = x.CategoryName,
                Description = x.Description,
                IsDeleted = x.IsDeleted,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
            })
            .FirstOrDefaultAsync();

        if (item == null)
        {
            return Result<CategoryResponse>.Failure("Category not found.", ErrorType.NotFound);
        }

        return Result<CategoryResponse>.Success(item);
    }

    public async Task<Result<CategoryResponse>> CreateAsync(CategoryRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.CategoryName))
        {
            return Result<CategoryResponse>.Failure("CategoryName is required.", ErrorType.Validation);
        }

        var name = request.CategoryName.Trim();

        bool exists = await _db.Categories
            .AnyAsync(x => x.CategoryName == name && !x.IsDeleted);

        if (exists)
        {
            return Result<CategoryResponse>.Failure("Category name already exists.", ErrorType.Conflict);
        }

        var entity = new Category
        {
            CategoryName = name,
            Description = request.Description?.Trim(),
            IsDeleted = false,
            CreatedAt = DateTime.Now
        };

        await _db.Categories.AddAsync(entity);
        await _db.SaveChangesAsync();

        var response = new CategoryResponse
        {
            CategoryId = entity.CategoryId,
            CategoryName = entity.CategoryName,
            Description = entity.Description,
            IsDeleted = entity.IsDeleted,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };

        return Result<CategoryResponse>.Success(response);
    }

    public async Task<Result<CategoryResponse>> UpdateAsync(int id, CategoryRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.CategoryName))
        {
            return Result<CategoryResponse>.Failure("CategoryName is required.", ErrorType.Validation);
        }

        var entity = await _db.Categories
            .FirstOrDefaultAsync(x => x.CategoryId == id && !x.IsDeleted);

        if (entity == null)
        {
            return Result<CategoryResponse>.Failure("Category not found.", ErrorType.NotFound);
        }

        var name = request.CategoryName.Trim();

        bool duplicate = await _db.Categories
            .AnyAsync(x => x.CategoryName == name && x.CategoryId != id && !x.IsDeleted);

        if (duplicate)
        {
            return Result<CategoryResponse>.Failure("Category name already exists.", ErrorType.Conflict);
        }

        entity.CategoryName = name;
        entity.Description = request.Description?.Trim();
        entity.UpdatedAt = DateTime.Now;

        await _db.SaveChangesAsync();

        var response = new CategoryResponse
        {
            CategoryId = entity.CategoryId,
            CategoryName = entity.CategoryName,
            Description = entity.Description,
            IsDeleted = entity.IsDeleted,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };

        return Result<CategoryResponse>.Success(response);
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        var entity = await _db.Categories
            .FirstOrDefaultAsync(x => x.CategoryId == id && !x.IsDeleted);

        if (entity == null)
        {
            return Result<bool>.Failure("Category not found.", ErrorType.NotFound);
        }

        entity.IsDeleted = true;
        entity.UpdatedAt = DateTime.Now;

        await _db.SaveChangesAsync();
        return Result<bool>.Success(true);
    }
}
