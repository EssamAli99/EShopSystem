using EShop.Domain.Entities;
using EShop.Shared.Common;

namespace EShop.Application.Interfaces;

public interface IProductService
{
    Task<Result<IReadOnlyList<Product>>> GetProducts();
    Task<Result<IReadOnlyList<Product>>> GetProductsByCategory(string category);
    Task<Result<Product>> GetProductById(int id);
}
