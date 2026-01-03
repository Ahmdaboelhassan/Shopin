using Microsoft.EntityFrameworkCore;
using Order.Models;

namespace Order.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    public DbSet<Models.Order> Orders { get; set; }
    public DbSet<OrderDetail> OrderDetails { get; set; }
}
