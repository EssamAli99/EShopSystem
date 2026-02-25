using EShop.Application.DTOs;
using EShop.MVC.Models;
using EShop.MVC.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EShop.MVC.Controllers;

public class AccountController : BaseController
{
    public AccountController(ApiService apiService) : base(apiService) { }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(LoginDto model)
    {
        var result = await _apiService.PostAsync<AuthResponseDto, LoginDto>("api/account/login", model);

        if (result.IsSuccess && result.Value?.Token != null)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, model.Email),
                new Claim("JWToken", result.Value.Token!) // Store JWT in a claim
            };
            var claimsIdentity = new ClaimsIdentity(claims, "EShopCookie");

            // 2. Sign in locally to the MVC App (Sets the Cookie)
            await HttpContext.SignInAsync("EShopCookie", new ClaimsPrincipal(claimsIdentity));

            return RedirectToAction("Index", "Home");
        }

        HandleApiErrors(result);
        return View(model);
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync("EShopCookie");
        return RedirectToAction("Login");
    }

    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _apiService.PostAsync<AuthResponseDto, RegisterViewModel>("api/account/register", model);

        if (result.IsSuccess && result.Value != null)
        {
            // Redirect to login after successful registration
            TempData["SuccessMessage"] = "Registration successful! Please log in.";
            return RedirectToAction("Login");
        }

        HandleApiErrors(result);
        return View(model);
    }
}