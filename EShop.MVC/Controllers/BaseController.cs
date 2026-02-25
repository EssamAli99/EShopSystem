using EShop.Application.Common;
using EShop.MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace EShop.MVC.Controllers;

public class BaseController : Controller
{
    protected readonly ApiService _apiService;

    public BaseController(ApiService apiService)
    {
        _apiService = apiService;
    }

    /// <summary>
    /// Helper to map API errors into the MVC ModelState
    /// </summary>
    protected void HandleApiErrors<T>(Result<T> result)
    {
        if (result.Errors != null && result.Errors.Any())
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }
        }
    }
}