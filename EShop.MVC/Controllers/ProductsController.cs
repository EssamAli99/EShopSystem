using EShop.Domain.Entities;
using EShop.MVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EShop.MVC.Controllers;

[Authorize]
public class ProductsController : BaseController
{
    public ProductsController(ApiService apiService) : base(apiService) { }

    public async Task<IActionResult> Index()
    {
        var result = await _apiService.GetAsync<List<Product>>("api/products");

        if (result.IsSuccess)
        {
            return View(result.Value);
        }

        HandleApiErrors(result);
        return View(new List<Product>());
    }
}