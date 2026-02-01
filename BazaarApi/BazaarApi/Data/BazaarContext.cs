using BazaarApi.Models;
using Microsoft.EntityFrameworkCore;
namespace BazaarApi.Data
{
    public class BazaarContext : DbContext
    {
        public BazaarContext(DbContextOptions<BazaarContext> options):base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Basket> Baskets { get; set; }
        public DbSet<BasketItem> BasketItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> orderItems { get; set; }
    }
}
