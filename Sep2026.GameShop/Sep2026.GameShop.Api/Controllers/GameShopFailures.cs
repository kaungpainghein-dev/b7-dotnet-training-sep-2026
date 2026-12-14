using Microsoft.AspNetCore.Mvc;
using Sep2026.GameShop.Domain;

namespace Sep2026.GameShop.Api.Controllers;

internal static class GameShopFailures
{
    internal static IActionResult ToActionResult(this GameShopServiceException failure) =>
        failure.Failure switch
        {
            GameShopFailure.NotFound => new NotFoundObjectResult(failure.Message),
            GameShopFailure.Conflict => new ConflictObjectResult(failure.Message),
            _ => new BadRequestObjectResult(failure.Message)
        };
}
