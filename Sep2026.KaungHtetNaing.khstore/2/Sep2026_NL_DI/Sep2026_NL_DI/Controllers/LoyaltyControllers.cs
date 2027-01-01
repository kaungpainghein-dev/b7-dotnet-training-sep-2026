using Microsoft.AspNetCore.Mvc;
using Sep2026_NL_DI.Domain.Features.LoyaltyFeature;

namespace Sep2026_NL_DI.Controllers;

/// I. Award points (POST events/process)
[Route("api/award-points")]
public class AwardPointsController : LoyaltyControllerBase
{
    private readonly ILoyaltyService _service;
    public AwardPointsController(ILoyaltyService service) => _service = service;

    [HttpPost]
    public async Task<IActionResult> Award([FromBody] AwardPointsRequest request, CancellationToken ct)
        => ToActionResult(await _service.AwardPointsAsync(request, ct));
}

/// II. Look up balance (GET accounts/lookup/{id})
[Route("api/lookup-balance")]
public class LookupBalanceController : LoyaltyControllerBase
{
    private readonly ILoyaltyService _service;
    public LookupBalanceController(ILoyaltyService service) => _service = service;

    [HttpGet("{externalUserId}")]
    public async Task<IActionResult> Lookup(string externalUserId, CancellationToken ct)
        => ToActionResult(await _service.LookupBalanceAsync(externalUserId, ct));
}

/// III. List rewards (GET rewards/active)
[Route("api/list-rewards")]
public class ListRewardsController : LoyaltyControllerBase
{
    private readonly ILoyaltyService _service;
    public ListRewardsController(ILoyaltyService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct)
        => ToActionResult(await _service.ListRewardsAsync(ct));
}

/// IV. Claim reward (POST redemption/claim)
[Route("api/claim-reward")]
public class ClaimRewardController : LoyaltyControllerBase
{
    private readonly ILoyaltyService _service;
    public ClaimRewardController(ILoyaltyService service) => _service = service;

    [HttpPost]
    public async Task<IActionResult> Claim([FromBody] ClaimRewardRequest request, CancellationToken ct)
        => ToActionResult(await _service.ClaimRewardAsync(request, ct));
}
