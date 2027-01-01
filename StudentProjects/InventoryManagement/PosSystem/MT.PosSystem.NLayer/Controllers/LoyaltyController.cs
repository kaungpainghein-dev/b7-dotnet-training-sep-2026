using Microsoft.AspNetCore.Mvc;
using MT.PosSystem.NLayer.Domain.Common;
using MT.PosSystem.NLayer.Domain.Features.LoyaltyFeature;

namespace MT.PosSystem.NLayer.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LoyaltyController : ControllerBase
{
    private readonly ILoyaltyService _loyaltyService;

    public LoyaltyController(ILoyaltyService loyaltyService)
    {
        _loyaltyService = loyaltyService;
    }

    [HttpPost("events")]
    public async Task<IActionResult> ProcessEvent(LoyaltyEventRequest request)
    {
        var result = await _loyaltyService.ProcessEventAsync(request);
        return ToActionResult(result);
    }

    [HttpGet("accounts/{externalUserId}")]
    public async Task<IActionResult> GetAccountLookup(string externalUserId)
    {
        var result = await _loyaltyService.GetAccountLookupAsync(externalUserId);
        return ToActionResult(result);
    }

    [HttpGet("rewards")]
    public async Task<IActionResult> GetActiveRewards()
    {
        var result = await _loyaltyService.GetActiveRewardsAsync();
        return ToActionResult(result);
    }

    [HttpPost("claim")]
    public async Task<IActionResult> ClaimReward(LoyaltyClaimRequest request)
    {
        var result = await _loyaltyService.ClaimRewardAsync(request);
        return ToActionResult(result);
    }

    private IActionResult ToActionResult<T>(Result<T> result)
    {
        if (result.IsSuccess)
        {
            return Ok(result.Data);
        }

        if (result.ErrorType == ErrorType.NotFound)
        {
            return NotFound(result.ErrorMessage);
        }

        if (result.ErrorType == ErrorType.Conflict)
        {
            return Conflict(result.ErrorMessage);
        }

        if (result.ErrorType == ErrorType.Disabled || result.ErrorType == ErrorType.ServiceUnavailable)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, result.ErrorMessage);
        }

        return BadRequest(result.ErrorMessage);
    }
}