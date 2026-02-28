using EShop.Application.Interfaces;
using EShop.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EShop.Application.Common;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        // Add other application services here
        return services;
    }
}
