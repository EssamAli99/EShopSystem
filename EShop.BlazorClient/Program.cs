using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using EShop.BlazorClient;
using Blazored.LocalStorage;
using EShop.BlazorClient.Services;
using EShop.BlazorClient.Providers;
using Microsoft.AspNetCore.Components.Authorization;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddBlazoredLocalStorage();
builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthenticationStateProvider>();
builder.Services.AddScoped<IAuthService, AuthService>();

// Configure HttpClient to talk to the API
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("https://localhost:44372/") });

await builder.Build().RunAsync();
