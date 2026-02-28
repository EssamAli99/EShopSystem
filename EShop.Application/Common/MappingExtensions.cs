using EShop.Domain.Entities;
using EShop.Shared.DTOs;

namespace EShop.Application.Common;

public static class MappingExtensions
{
    public static ProductDto MapToDto(this Product p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Description = p.Description,
        Price = p.Price,
        StockQuantity = p.StockQuantity,
        Category = p.Category
    };
}
