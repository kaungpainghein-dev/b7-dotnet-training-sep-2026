using Microsoft.EntityFrameworkCore;
using MT.PosSystem.NLayer.DataAccess.AppDbContextModels;
using MT.PosSystem.NLayer.Domain.Common;

namespace MT.PosSystem.NLayer.Domain.Features.ProductFeature;

public class ProductService : IProductService
{
    private readonly AppDbContext _db;

    public ProductService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Result<List<ProductResponse>>> GetAllAsync()
    {
        List<ProductResponse> lst = await _db.Products
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.ProductId)
            .Select(x => new ProductResponse
            {
                ProductId = x.ProductId,
                ProductName = x.ProductName,
                Sku = x.Sku,
                CategoryId = x.CategoryId,
                CategoryName = x.Category.CategoryName,
                UnitPrice = x.UnitPrice,
                StockQuantity = x.StockQuantity,
                IsDeleted = x.IsDeleted,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
            })
            .ToListAsync();

        return Result<List<ProductResponse>>.Success(lst);
    }

    public async Task<Result<ProductResponse>> GetByIdAsync(int id)
    {
        ProductResponse? item = await _db.Products
            .AsNoTracking()
            .Where(x => x.ProductId == id && !x.IsDeleted)
            .Select(x => new ProductResponse
            {
                ProductId = x.ProductId,
                ProductName = x.ProductName,
                Sku = x.Sku,
                CategoryId = x.CategoryId,
                CategoryName = x.Category.CategoryName,
                UnitPrice = x.UnitPrice,
                StockQuantity = x.StockQuantity,
                IsDeleted = x.IsDeleted,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
            })
            .FirstOrDefaultAsync();

        if (item == null)
        {
            return Result<ProductResponse>.Failure("Product not found.", ErrorType.NotFound);
        }

        return Result<ProductResponse>.Success(item);
    }

    public async Task<Result<List<ProductResponse>>> SearchAsync(string? keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return await GetAllAsync();
        }

        var term = keyword.Trim();

        List<ProductResponse> lst = await _db.Products
            .AsNoTracking()
            .Where(x => !x.IsDeleted && (x.ProductName.Contains(term) || x.Sku.Contains(term)))
            .OrderBy(x => x.ProductId)
            .Select(x => new ProductResponse
            {
                ProductId = x.ProductId,
                ProductName = x.ProductName,
                Sku = x.Sku,
                CategoryId = x.CategoryId,
                CategoryName = x.Category.CategoryName,
                UnitPrice = x.UnitPrice,
                StockQuantity = x.StockQuantity,
                IsDeleted = x.IsDeleted,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
            })
            .ToListAsync();

        return Result<List<ProductResponse>>.Success(lst);
    }

    public async Task<Result<ProductResponse>> CreateAsync(ProductRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.ProductName) || string.IsNullOrWhiteSpace(request.Sku))
        {
            return Result<ProductResponse>.Failure("ProductName and Sku are required.", ErrorType.Validation);
        }

        if (request.UnitPrice < 0 || request.StockQuantity < 0)
        {
            return Result<ProductResponse>.Failure("UnitPrice and StockQuantity must be >= 0.", ErrorType.Validation);
        }

        bool categoryExists = await _db.Categories
            .AnyAsync(x => x.CategoryId == request.CategoryId && !x.IsDeleted);

        if (!categoryExists)
        {
            return Result<ProductResponse>.Failure("Category not found.", ErrorType.NotFound);
        }

        var sku = request.Sku.Trim();

        bool skuExists = await _db.Products
            .AnyAsync(x => x.Sku == sku && !x.IsDeleted);

        if (skuExists)
        {
            return Result<ProductResponse>.Failure("SKU already exists.", ErrorType.Conflict);
        }

        var entity = new Product
        {
            ProductName = request.ProductName.Trim(),
            Sku = sku,
            CategoryId = request.CategoryId,
            UnitPrice = request.UnitPrice,
            StockQuantity = request.StockQuantity,
            IsDeleted = false,
            CreatedAt = DateTime.Now
        };

        await _db.Products.AddAsync(entity);
        await _db.SaveChangesAsync();

        return await GetByIdAsync(entity.ProductId);
    }

    public async Task<Result<ProductResponse>> UpdateAsync(int id, ProductRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.ProductName) || string.IsNullOrWhiteSpace(request.Sku))
        {
            return Result<ProductResponse>.Failure("ProductName and Sku are required.", ErrorType.Validation);
        }

        if (request.UnitPrice < 0 || request.StockQuantity < 0)
        {
            return Result<ProductResponse>.Failure("UnitPrice and StockQuantity must be >= 0.", ErrorType.Validation);
        }

        var entity = await _db.Products
            .FirstOrDefaultAsync(x => x.ProductId == id && !x.IsDeleted);

        if (entity == null)
        {
            return Result<ProductResponse>.Failure("Product not found.", ErrorType.NotFound);
        }

        bool categoryExists = await _db.Categories
            .AnyAsync(x => x.CategoryId == request.CategoryId && !x.IsDeleted);

        if (!categoryExists)
        {
            return Result<ProductResponse>.Failure("Category not found.", ErrorType.NotFound);
        }

        var sku = request.Sku.Trim();

        bool duplicateSku = await _db.Products
            .AnyAsync(x => x.Sku == sku && x.ProductId != id && !x.IsDeleted);

        if (duplicateSku)
        {
            return Result<ProductResponse>.Failure("SKU already exists.", ErrorType.Conflict);
        }

        entity.ProductName = request.ProductName.Trim();
        entity.Sku = sku;
        entity.CategoryId = request.CategoryId;
        entity.UnitPrice = request.UnitPrice;
        entity.StockQuantity = request.StockQuantity;
        entity.UpdatedAt = DateTime.Now;

        await _db.SaveChangesAsync();

        return await GetByIdAsync(entity.ProductId);
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        var entity = await _db.Products
            .FirstOrDefaultAsync(x => x.ProductId == id && !x.IsDeleted);

        if (entity == null)
        {
            return Result<bool>.Failure("Product not found.", ErrorType.NotFound);
        }

        entity.IsDeleted = true;
        entity.UpdatedAt = DateTime.Now;

        await _db.SaveChangesAsync();
        return Result<bool>.Success(true);
    }
}
