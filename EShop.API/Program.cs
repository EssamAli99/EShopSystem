using EShop.API.Extensions;
using EShop.Application.Common;
using EShop.Domain.Entities;
using EShop.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Setup Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Setup Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// 3. Setup JWT Authentication
builder.Services.AddJwtAuthentication(builder.Configuration);

builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddApplicationServices();

builder.Services.AddCors(options =>
{
    //"https://localhost:7147", "https://localhost:44372", "https://localhost:7139/", "https://localhost:7203/"
    options.AddPolicy("AllowClientApps", policy =>
        policy.WithOrigins("https://localhost:7139/", "https://localhost:7203/") // MVC and Blazor ports
               .AllowAnyMethod()
               .AllowAnyHeader()
               .AllowCredentials());
});



builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); // We will configure this for JWT later

var app = builder.Build();

app.UseMiddleware<EShop.API.Middleware.ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowClientApps");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();