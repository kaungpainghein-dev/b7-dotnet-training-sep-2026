using Book.Domain.Common;
using Book.Domain.Features.OrderFeature;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;


namespace Book.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            var result = await _orderService.GetOrders();
            return HandleResult(result);
        }

        [HttpPost("buy")]
        public async Task<IActionResult>BuyBook(BuyBookRequest request)
        {
            var reault = await _orderService.BuyBook(request);
            return HandleResult(reault);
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
}
