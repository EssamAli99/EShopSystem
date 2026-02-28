using EShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EShop.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Product> Products { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
