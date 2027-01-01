namespace MT.PosSystem.NLayer.Domain.Features.CustomerFeature;

public class CustomerRequest
{
    public string CustomerCode { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string? Phone { get; set; }
    public string? Email { get; set; }
}

public class CustomerResponse
{
    public int CustomerId { get; set; }
    public string CustomerCode { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int? LoyaltyPointsBalance { get; set; }
    public string? LoyaltyMessage { get; set; }
}
