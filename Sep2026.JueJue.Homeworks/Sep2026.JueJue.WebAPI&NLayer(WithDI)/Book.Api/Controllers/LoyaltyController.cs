using Book.Domain.Common;
using Book.Domain.Features.LoyaltyFeature;
using Microsoft.AspNetCore.Mvc;

namespace Book.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LoyaltyController : ControllerBase
{
    private readonly ILoyaltyService _loyaltyService;

    public LoyaltyController(ILoyaltyService loyaltyService)
    {
        _loyaltyService = loyaltyService;
    }

    // Check customer's current point balance
    [HttpGet("balance/{externalUserId}")]
    public async Task<IActionResult> GetBalance(string externalUserId)
    {
        var result = await _loyaltyService.GetBalance(externalUserId);
        return HandleResult(result);
    }

    // List active rewards from LoyaltyDesk
    [HttpGet("rewards")]
    public async Task<IActionResult> GetActiveRewards()
    {
        var result = await _loyaltyService.GetActiveRewards();
        return HandleResult(result);
    }

    // Claim/redeem a reward using the customer's points
    [HttpPost("claim")]
    public async Task<IActionResult> ClaimReward(ClaimRewardRequest request)
    {
        var result = await _loyaltyService.ClaimReward(request);
        return HandleResult(result);
    }

    private IActionResult HandleResult(Result result)
    {
        return result.Status switch
        {
            ResultStatus.Success => Ok(result),
            ResultStatus.NotFound => NotFound(result),
            ResultStatus.ValidationError => BadRequest(result),
            _ => StatusCode(500, result)
        };
    }
}