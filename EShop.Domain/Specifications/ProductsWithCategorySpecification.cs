using EShop.Domain.Entities;

namespace EShop.Domain.Specifications;

public class ProductsWithCategorySpecification : BaseSpecification<Product>
{
    // Specification for filtering by category and ordering by Name
    public ProductsWithCategorySpecification(string category) : base(x => x.Category == category)
    {
        AddOrderBy(x => x.Name);
    }
}