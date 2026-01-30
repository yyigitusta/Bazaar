using BazaarApi.Models;
using Microsoft.EntityFrameworkCore;
namespace BazaarApi.Data
{
    public class BazaarContext : DbContext
    {
        public BazaarContext(DbContextOptions<BazaarContext> options):base(options) { }

        public DbSet<User> Users { get; set; }
    }
}
