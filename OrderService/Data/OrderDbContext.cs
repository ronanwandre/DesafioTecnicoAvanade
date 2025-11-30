using Microsoft.EntityFrameworkCore;
using OrderService.Models; // necessário para Order e OrderItem

namespace OrderService.Data
{
    public class OrderDbContext : DbContext
    {
        public OrderDbContext(DbContextOptions<OrderDbContext> opts) : base(opts) {}

        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    }
}
