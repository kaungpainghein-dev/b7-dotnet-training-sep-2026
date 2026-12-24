using Book.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Book.Domain.Features.LoyaltyFeature;

public interface ILoyaltyService
{
    Task<Result<AwardPointsResponse>> AwardPoints(AwardPointsRequest request);
    Task<Result<LoyaltyBalanceResponse>> GetBalance(string externalUserId);
    Task<Result<List<LoyaltyRewardResponse>>> GetActiveRewards();

    Task<Result<ClaimRewardResponse>> ClaimReward(ClaimRewardRequest request);
}
