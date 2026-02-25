using EShop.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EShop.Infrastructure.Persistence;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Product> Products { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder); // Required for Identity

        // Simple configuration for Price precision
        builder.Entity<Product>().Property(p => p.Price).HasPrecision(18, 2);
        builder.Entity<OrderItem>().Property(p => p.UnitPrice).HasPrecision(18, 2);
        builder.Entity<Order>().Property(p => p.TotalAmount).HasPrecision(18, 2);
    }
}