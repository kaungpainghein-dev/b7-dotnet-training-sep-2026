using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MT.PosSystem.NLayer.Domain.Features.LoyaltyFeature;

public class LoyaltyEventRequest
{
    public string ExternalUserId { get; set; } = null!;
    public string? FullName { get; set; }
    public string? EventKey { get; set; }
    public decimal CustomerAmount { get; set; }
    public string? ReferenceId { get; set; }
    public string? Mobile { get; set; }
    public string? Email { get; set; }
}

public class LoyaltyEventResponse
{
    public int CurrentBalance { get; set; }
}

public class LoyaltyAccountResponse
{
    public Guid AccountId { get; set; }
    public string ExternalUserId { get; set; } = null!;
    public string? FullName { get; set; }
    public int CurrentBalance { get; set; }
    public int LifetimePoints { get; set; }
}

public class LoyaltyRewardResponse
{
    public Guid Id { get; set; }
    public string SystemId { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Description { get; set; } = string.Empty;
    public int PointCost { get; set; }
    public int StockQuantity { get; set; }
    public bool IsActive { get; set; }
}

public class LoyaltyClaimRequest
{
    public string ExternalUserId { get; set; } = null!;
    public Guid RewardId { get; set; }
    public string? ReferenceId { get; set; }
    public string? Notes { get; set; }
}
public class LoyaltyClaimResponse
{
    public bool Success { get; set; }
}
