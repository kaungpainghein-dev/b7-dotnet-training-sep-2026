
using MT.PosSystem.NLayer.Domain.Common;

namespace MT.PosSystem.NLayer.Domain.Features.LoyaltyFeature;

public interface ILoyaltyService
{
    Task<Result<LoyaltyEventResponse>> ProcessEventAsync(LoyaltyEventRequest request);
    Task<Result<LoyaltyAccountResponse>> GetAccountLookupAsync(string externalUserId);
    Task<Result<List<LoyaltyRewardResponse>>> GetActiveRewardsAsync();
    Task<Result<LoyaltyClaimResponse>> ClaimRewardAsync(LoyaltyClaimRequest request);
}