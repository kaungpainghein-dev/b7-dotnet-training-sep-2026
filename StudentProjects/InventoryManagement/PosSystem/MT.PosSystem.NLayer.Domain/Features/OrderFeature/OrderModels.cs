namespace MT.PosSystem.NLayer.Domain.Features.OrderFeature;

public class OrderRequest
{
    public int? CustomerId { get; set; }
    public string PaymentMethod { get; set; } = "Cash";
    public decimal PaidAmount { get; set; }
    public List<OrderDetailRequest> Items { get; set; } = new();
}

public class OrderDetailRequest
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public class OrderResponse
{
    public int OrderId { get; set; }
    public int? CustomerId { get; set; }
    public string? CustomerCode { get; set; }
    public string? CustomerName { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string PaymentMethod { get; set; } = null!;
    public decimal PaidAmount { get; set; }
    public decimal ChangeAmount { get; set; }
    public string Status { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public int? LoyaltyPointsBalance { get; set; }
    public string? LoyaltyMessage { get; set; }
    public List<OrderDetailResponse> Items { get; set; } = new();
}

public class OrderDetailResponse
{
    public int OrderDetailId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal SubTotal { get; set; }
}
