using Microsoft.AspNetCore.Mvc;
using Sep2026_NL_DI.Domain.Features.LoyaltyFeature;

namespace Sep2026_NL_DI.Controllers;

[ApiController]
public abstract class LoyaltyControllerBase : ControllerBase
{
    protected IActionResult ToActionResult<T>(ApiResult<T> r)
        => r.IsSuccess ? Ok(r.Data) : StatusCode(r.StatusCode, new { error = r.Error });
}
