using Microsoft.AspNetCore.Mvc;
using MT.PosSystem.NLayer.Domain.Common;
using MT.PosSystem.NLayer.Domain.Features.OrderFeature;

namespace MT.PosSystem.NLayer.Controllers;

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
    public async Task<IActionResult> GetAll()
    {
        var result = await _orderService.GetAllAsync();
        return Ok(result.Data);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _orderService.GetByIdAsync(id);
        if (result.IsSuccess)
        {
            return Ok(result.Data);
        }

        if (result.ErrorType == ErrorType.NotFound)
        {
            return NotFound(result.ErrorMessage);
        }

        return BadRequest(result.ErrorMessage);
    }

    [HttpPost]
    public async Task<IActionResult> Create(OrderRequest request)
    {
        var result = await _orderService.CreateAsync(request);
        if (result.IsSuccess)
        {
            return CreatedAtAction(nameof(GetById), new { id = result.Data!.OrderId }, result.Data);
        }

        if (result.ErrorType == ErrorType.NotFound)
        {
            return NotFound(result.ErrorMessage);
        }

        return BadRequest(result.ErrorMessage);
    }
}
