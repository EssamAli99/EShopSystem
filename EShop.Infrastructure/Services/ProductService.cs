using EShop.Application.Common;
using EShop.Application.Interfaces;
using EShop.Domain.Entities;
using EShop.Domain.Specifications;

namespace EShop.Infrastructure.Services
{
    public class ProductService 
    {
        private readonly IGenericRepository<Product> _repo;
        public ProductService(IGenericRepository<Product> repo) => _repo = repo;

        public async Task<Result<IReadOnlyList<Product>>> GetProducts()
        {
            var products = await _repo.ListAllAsync();
            return Result<IReadOnlyList<Product>>.Success(products);
        }
        public async Task<Result<IReadOnlyList<Product>>> GetProductsByCategory(string category)
        {
            var spec = new ProductsWithCategorySpecification(category); // Custom Spec
            var products = await _repo.ListWithSpecAsync(spec);
            return Result<IReadOnlyList<Product>>.Success(products);
        }

        public async Task<Result<Product>> GetProductById(int id)
        {
            var product = await _repo.GetByIdAsync(id);
            if (product == null)
                return Result<Product>.Failure(["Product not found"]);
            return Result<Product>.Success(product);
        }
    }
}
