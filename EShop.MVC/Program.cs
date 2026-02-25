using EShop.MVC.Services;
using EShop.MVC.Validators;
using FluentValidation;
using FluentValidation.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddHttpContextAccessor(); // Critical for ApiService to get the token
builder.Services.AddScoped<ApiService>();

// Register HttpClient to communicate with the API
builder.Services.AddHttpClient("EShopAPI", client =>
{
    client.BaseAddress = new Uri("https://localhost:44372/"); 
});

// Configure local Cookie Authentication for the MVC App
builder.Services.AddAuthentication("EShopCookie")
    .AddCookie("EShopCookie", options =>
    {
        options.Cookie.Name = "EShop.Auth.Cookie";
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
    });

builder.Services.AddHttpContextAccessor();
builder.Services.AddValidatorsFromAssemblyContaining<RegisterViewModelValidator>();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();
var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication(); // Use local cookies
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();