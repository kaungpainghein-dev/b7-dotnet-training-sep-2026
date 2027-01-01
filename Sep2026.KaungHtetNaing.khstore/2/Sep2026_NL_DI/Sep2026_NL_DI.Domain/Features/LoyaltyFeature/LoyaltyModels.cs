using System.ComponentModel.DataAnnotations;

namespace Sep2026_NL_DI.Domain.Features.LoyaltyFeature;

/// <summary>Bound to appsettings.json -> "ThirdPartyApi".</summary>
public class ThirdPartyApiOptions
{
    public const string SectionName = "ThirdPartyApi";

    public string ApiBaseUrl { get; set; } = string.Empty;
    public string SystemId { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public string EventKey { get; set; } = "PURCHASE";
}

/// <summary>Generic result so controllers can map to HTTP status codes.</summary>
public class ApiResult<T>
{
    public bool IsSuccess { get; init; }
    public int StatusCode { get; init; }
    public string? Error { get; init; }
    public T? Data { get; init; }

    public static ApiResult<T> Ok(T data, int status = 200) => new() { IsSuccess = true, StatusCode = status, Data = data };
    public static ApiResult<T> Fail(int status, string error) => new() { IsSuccess = false, StatusCode = status, Error = error };
}

// ---------- Our own API requests ----------
public class AwardPointsRequest
{
    [Required] public string ExternalUserId { get; set; } = null!;
    [Required] public string CustomerName { get; set; } = null!;
    public string? Mobile { get; set; }
    public string? Email { get; set; }
    /// <summary>KhstoreId of the product in tbl_khstore</summary>
    [Range(1, int.MaxValue)] public int KhstoreId { get; set; }
}

public class ClaimRewardRequest
{
    [Required] public string ExternalUserId { get; set; } = null!;
    [Required] public string RewardId { get; set; } = null!;
}

// ---------- Our own API responses ----------
public class AwardPointsResponse
{
    public string ReferenceId { get; set; } = null!;
    public string ProductName { get; set; } = null!;
    public decimal CustomerPurchaseAmount { get; set; }
    public decimal CurrentBalance { get; set; }
}

public class ClaimRewardResponse
{
    public string ReferenceId { get; set; } = null!;
    public bool Success { get; set; }
    public decimal? CurrentBalance { get; set; }
}

// ---------- Third-party payloads ----------
public class ThirdPartyEventRequest
{
    public string ExternalUserId { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string? Mobile { get; set; }
    public string? Email { get; set; }
    public string EventKey { get; set; } = null!;
    public decimal CustomerAmount { get; set; }
    public string ReferenceId { get; set; } = null!;
}

public class BalanceResponse
{
    public decimal CurrentBalance { get; set; }
}

public class AccountLookupResponse
{
    public string? AccountId { get; set; }
    public string? ExternalUserId { get; set; }
    public string? FullName { get; set; }
    public decimal CurrentBalance { get; set; }
    public decimal LifetimePoints { get; set; }
}

public class RewardResponse
{
    public string? Id { get; set; }
    public string? SystemId { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public decimal PointCost { get; set; }
    public int? StockQuantity { get; set; }
    public bool IsActive { get; set; }
}

public class ThirdPartyClaimRequest
{
    public string ExternalUserId { get; set; } = null!;
    public string RewardId { get; set; } = null!;
    public string ReferenceId { get; set; } = null!;
}

public class ClaimApiResponse
{
    public bool Success { get; set; }
}

