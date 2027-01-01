namespace MT.PosSystem.NLayer.Domain.Features.CategoryFeature;

public class CategoryRequest
{
    public string CategoryName { get; set; } = null!;
    public string? Description { get; set; }
}

public class CategoryResponse
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
