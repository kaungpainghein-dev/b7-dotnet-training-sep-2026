using Microsoft.AspNetCore.Mvc;
using MT.PosSystem.NLayer.Domain.Common;
using MT.PosSystem.NLayer.Domain.Features.ProductFeature;

namespace MT.PosSystem.NLayer.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _productService.GetAllAsync();
        return Ok(result.Data);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _productService.GetByIdAsync(id);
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

    [HttpGet("search")]
    public async Task<IActionResult> Search(string? keyword)
    {
        var result = await _productService.SearchAsync(keyword);
        return Ok(result.Data);
    }

    [HttpPost]
    public async Task<IActionResult> Create(ProductRequest request)
    {
        var result = await _productService.CreateAsync(request);
        if (result.IsSuccess)
        {
            return CreatedAtAction(nameof(GetById), new { id = result.Data!.ProductId }, result.Data);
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

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, ProductRequest request)
    {
        var result = await _productService.UpdateAsync(id, request);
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
        var result = await _productService.DeleteAsync(id);
        if (result.IsSuccess)
        {
            return Ok("Product deleted successfully.");
        }

        if (result.ErrorType == ErrorType.NotFound)
        {
            return NotFound(result.ErrorMessage);
        }

        return BadRequest(result.ErrorMessage);
    }
}
