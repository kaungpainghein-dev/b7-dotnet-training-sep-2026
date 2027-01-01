namespace MT.PosSystem.NLayer.Domain.Features.ProductFeature;

public class ProductRequest
{
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public int CategoryId { get; set; }
    public decimal UnitPrice { get; set; }
    public int StockQuantity { get; set; }
}

public class ProductResponse
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public int StockQuantity { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
