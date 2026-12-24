namespace Book.Domain.Features.LoyaltyFeature;

// Request body for POST /api/v1/events/process
public class AwardPointsRequest
{
    public string ExternalUserId { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public string EventKey { get; set; } = "PURCHASE";
    public decimal CustomerAmount { get; set; }
    public string? ReferenceId { get; set; }
}

public class AwardPointsResponse
{
    public int CurrentBalance { get; set; }
}

// Response for GET /api/v1/accounts/lookup/{externalUserId}
public class LoyaltyBalanceResponse
{
    public string AccountId { get; set; } = string.Empty;
    public string ExternalUserId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public int CurrentBalance { get; set; }
    public int LifetimePoints { get; set; }
}

// Response item for GET /api/v1/rewards/active
public class LoyaltyRewardResponse
{
    public string Id { get; set; } = string.Empty;
    public string SystemId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int PointCost { get; set; }
    public int StockQuantity { get; set; }
    public bool IsActive { get; set; }
}

// Request & response for POST /api/v1/redemption/claim
public class ClaimRewardRequest
{
    public string ExternalUserId { get; set; } = string.Empty;
    public string RewardId { get; set; } = string.Empty;
    public string? ReferenceId { get; set; }
}

public class ClaimRewardResponse
{
    public bool Success { get; set; }
}