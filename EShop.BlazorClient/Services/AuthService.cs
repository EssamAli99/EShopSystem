using System.Net.Http.Json;
using Blazored.LocalStorage;
using EShop.BlazorClient.Providers;
using EShop.Shared.Common;
using EShop.Shared.DTOs;
using Microsoft.AspNetCore.Components.Authorization;

namespace EShop.BlazorClient.Services;

public class AuthService : IAuthService
{
    private readonly HttpClient _httpClient;
    private readonly AuthenticationStateProvider _authenticationStateProvider;
    private readonly ILocalStorageService _localStorage;

    public AuthService(HttpClient httpClient,
                       AuthenticationStateProvider authenticationStateProvider,
                       ILocalStorageService localStorage)
    {
        _httpClient = httpClient;
        _authenticationStateProvider = authenticationStateProvider;
        _localStorage = localStorage;
    }

    public async Task<Result<AuthResponseDto>> RegisterAsync(RegisterDto registerModel)
    {
        var response = await _httpClient.PostAsJsonAsync("api/account/register", registerModel);
        var result = await response.Content.ReadFromJsonAsync<Result<AuthResponseDto>>();
        return result!;
    }

    public async Task<Result<AuthResponseDto>> LoginAsync(LoginDto loginModel)
    {
        var response = await _httpClient.PostAsJsonAsync("api/account/login", loginModel);
        var result = await response.Content.ReadFromJsonAsync<Result<AuthResponseDto>>();

        if (result!.IsSuccess)
        {
            await _localStorage.SetItemAsync("authToken", result.Value!.Token);
            ((CustomAuthenticationStateProvider)_authenticationStateProvider).MarkUserAsAuthenticated(result.Value.Token!);
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", result.Value.Token);
        }

        return result;
    }

    public async Task LogoutAsync()
    {
        await _localStorage.RemoveItemAsync("authToken");
        ((CustomAuthenticationStateProvider)_authenticationStateProvider).MarkUserAsLoggedOut();
        _httpClient.DefaultRequestHeaders.Authorization = null;
    }
}
