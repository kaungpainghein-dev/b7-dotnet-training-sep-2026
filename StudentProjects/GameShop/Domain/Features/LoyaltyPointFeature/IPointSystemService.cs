using Sep2026.GameShop.Domain.Shared.PointSystemClient.Models;

namespace Sep2026.GameShop.Domain.Features.LoyaltyPointFeature;

public interface IPointSystemService
{
    Task<ViewBalanceResponse> ViewBalanceAsync(int customerId);
    Task<List<ViewRewardsResponse>> ViewRewardsAsync();
    Task<PointSystemResponse> ClaimRewardAsync(CustomClaimRewardRequest request);
    Task<string> AddPointAsync(CustomAddPointRequest request);
}
