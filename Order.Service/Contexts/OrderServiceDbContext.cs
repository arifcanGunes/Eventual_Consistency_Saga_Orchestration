using Microsoft.EntityFrameworkCore;

namespace Order.Service.Contexts;

public class OrderServiceDbContext: DbContext
{
    public OrderServiceDbContext(DbContextOptions options): base(options)
    {
    }
    public DbSet<Models.Order> Orders { get; set; }
    public DbSet<Models.OrderItem> OrderItems { get; set; }
}