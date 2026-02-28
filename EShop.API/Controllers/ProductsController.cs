using EShop.Application.Interfaces;
using EShop.Application.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EShop.Shared.DTOs;
using EShop.Shared.Common;

namespace EShop.API.Controllers;

[Authorize] // Protected endpoint
public class ProductsController : BaseApiController
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<IActionResult> GetProducts()
    {
        var result = await _productService.GetProducts();
        if (result.IsSuccess && result.Value != null)
        {
            var dtos = result.Value.Select(p => p.MapToDto()).ToList();
            return Ok(Result<IReadOnlyList<ProductDto>>.Success(dtos));
        }
        return HandleResult(result);
    }

    [HttpGet("category/{category}")]
    public async Task<IActionResult> GetByCategory(string category)
    {
        var result = await _productService.GetProductsByCategory(category);
        if (result.IsSuccess && result.Value != null)
        {
            var dtos = result.Value.Select(p => p.MapToDto()).ToList();
            return Ok(Result<IReadOnlyList<ProductDto>>.Success(dtos));
        }
        return HandleResult(result);
    }
}