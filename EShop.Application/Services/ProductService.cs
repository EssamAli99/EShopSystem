using EShop.Shared.Common;
using EShop.Application.Interfaces;
using EShop.Domain.Entities;
using EShop.Domain.Specifications;
using EShop.Application.Common;
using Microsoft.EntityFrameworkCore;

namespace EShop.Application.Services;

public class ProductService : IProductService
{
    private readonly IApplicationDbContext _context;
    public ProductService(IApplicationDbContext context) => _context = context;

    public async Task<Result<IReadOnlyList<Product>>> GetProducts()
    {
        var products = await _context.Products.ToListAsync();
        return Result<IReadOnlyList<Product>>.Success(products);
    }

    public async Task<Result<IReadOnlyList<Product>>> GetProductsByCategory(string category)
    {
        var spec = new ProductsWithCategorySpecification(category);
        var products = await SpecificationEvaluator<Product>.GetQuery(_context.Products.AsQueryable(), spec).ToListAsync();
        return Result<IReadOnlyList<Product>>.Success(products);
    }

    public async Task<Result<Product>> GetProductById(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null)
            return Result<Product>.Failure(["Product not found"]);
        return Result<Product>.Success(product);
    }
}
