using Microsoft.AspNetCore.Mvc;
using MT.PosSystem.NLayer.Domain.Common;
using MT.PosSystem.NLayer.Domain.Features.CustomerFeature;

namespace MT.PosSystem.NLayer.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CustomerController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomerController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _customerService.GetAllAsync();
        return Ok(result.Data);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _customerService.GetByIdAsync(id);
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

    [HttpGet("lookup")]
    public async Task<IActionResult> Lookup(string? keyword)
    {
        var result = await _customerService.LookupAsync(keyword);
        return Ok(result.Data);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CustomerRequest request)
    {
        var result = await _customerService.CreateAsync(request);
        if (result.IsSuccess)
        {
            return CreatedAtAction(nameof(GetById), new { id = result.Data!.CustomerId }, result.Data);
        }

        if (result.ErrorType == ErrorType.Conflict)
        {
            return Conflict(result.ErrorMessage);
        }

        return BadRequest(result.ErrorMessage);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, CustomerRequest request)
    {
        var result = await _customerService.UpdateAsync(id, request);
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

        return BadRequest(result.ErrorMessage);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _customerService.DeleteAsync(id);
        if (result.IsSuccess)
        {
            return Ok("Customer deleted successfully.");
        }

        if (result.ErrorType == ErrorType.NotFound)
        {
            return NotFound(result.ErrorMessage);
        }

        return BadRequest(result.ErrorMessage);
    }
}
