using EShop.Application.Common;
using System.Net.Http.Headers;

namespace EShop.MVC.Services;

public class ApiService 
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ApiService(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
    {
        _httpClientFactory = httpClientFactory;
        _httpContextAccessor = httpContextAccessor;
    }

    private HttpClient GetClient()
    {
        var client = _httpClientFactory.CreateClient("EShopAPI");

        // Automatically find the JWT in the User's Claims and attach it
        var token = _httpContextAccessor.HttpContext?.User.FindFirst("JWToken")?.Value;
        if (!string.IsNullOrEmpty(token))
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return client;
    }

    public async Task<Result<T>> GetAsync<T>(string endpoint)
    {
        var response = await GetClient().GetAsync(endpoint);
        return await ProcessResponse<T>(response);
    }

    public async Task<Result<T>> PostAsync<T, TData>(string endpoint, TData data)
    {
        var response = await GetClient().PostAsJsonAsync(endpoint, data);
        return await ProcessResponse<T>(response);
    }

    private async Task<Result<T>> ProcessResponse<T>(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<Result<T>>();
            return result ?? Result<T>.Failure(["Empty response from API"]);
        }

        // If the API returned a 400/401/500, try to parse the Result object for error messages
        try
        {
            var errorResult = await response.Content.ReadFromJsonAsync<Result<T>>();
            return errorResult ?? Result<T>.Failure([$"API Error: {response.StatusCode}"]);
        }
        catch
        {
            return Result<T>.Failure([$"HTTP Error: {response.StatusCode}"]);
        }
    }
}