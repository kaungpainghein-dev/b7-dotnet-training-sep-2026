using Sep2026.GameShop.Domain.Shared.PointSystemService.Models;

namespace Sep2026.GameShop.Domain.Shared.PointSystemService
{
    public interface IPointSystemService
    {
        Task<string> ExecuteAsync(HttpRequestMessage request);
        Task<PointSystemModel.AccountLookUpResponse> GetAccountLookUpAsync(int customerId);
        Task<List<PointSystemModel.RewardResponse>> GetRewardsAsync();
        Task<bool> PostClaimRewardAsync(PointSystemModel.ClaimRewardRequest request);
        Task<PointSystemModel.ProcessEventResponse> PostProcessEventAsync(PointSystemModel.ProcessEventRequest request);
        Task<string> ExecuteProcessEventAsync(PointSystemModel.CustomProcessEventRequest request);
    }
}