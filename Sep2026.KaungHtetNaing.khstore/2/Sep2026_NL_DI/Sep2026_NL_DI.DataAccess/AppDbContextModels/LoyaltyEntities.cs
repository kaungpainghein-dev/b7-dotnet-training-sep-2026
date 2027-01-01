namespace Sep2026_NL_DI.DataAccess.AppDbContextModels;

public class TblCustomer
{
    public int CustomerId { get; set; }
    public string ExternalUserId { get; set; } = null!;
    public string CustomerName { get; set; } = null!;
    public string? Mobile { get; set; }
    public string? Email { get; set; }
    public decimal CurrentBalance { get; set; }

    public bool IsDelete { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public byte[] Rowversion { get; set; } = null!;
}

public class TblOrder
{
    public int OrderId { get; set; }
    /// yyyyMMdd_OrderId - 
    public string ReferenceId { get; set; } = null!;
    public int CustomerId { get; set; }
    public int KhstoreId { get; set; }
    public string ProductName { get; set; } = null!;
    public decimal CustomerPurchaseAmount { get; set; }
    public string EventKey { get; set; } = null!;
    public string Status { get; set; } = null!;    
    public decimal? BalanceAfter { get; set; }
    public string? ErrorMessage { get; set; }

    public bool IsDelete { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public byte[] Rowversion { get; set; } = null!;

    public TblCustomer Customer { get; set; } = null!;
}

public class TblClaim
{
    public int ClaimId { get; set; }
    /// CLAIM_yyyyMMdd_ClaimId 
    public string ReferenceId { get; set; } = null!;
    public int CustomerId { get; set; }
    public string RewardId { get; set; } = null!;
    public string Status { get; set; } = null!;    
    public decimal? BalanceAfter { get; set; }
    public string? ErrorMessage { get; set; }

    public bool IsDelete { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public byte[] Rowversion { get; set; } = null!;

    public TblCustomer Customer { get; set; } = null!;
}

