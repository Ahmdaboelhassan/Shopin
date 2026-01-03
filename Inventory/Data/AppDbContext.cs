using Inventory.Models;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }
    public DbSet<ProductsStock> ProductsStocks { get; set; }
}
