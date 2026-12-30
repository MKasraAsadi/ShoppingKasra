using Microsoft.EntityFrameworkCore;
using ShoppingKasra.Entities;

namespace ShoppingKasraAPI.Data
{
    public class CatalugeDbContext : DbContext
    {
        public CatalugeDbContext(DbContextOptions<CatalugeDbContext> options):base(options)
        {
            
        }
        public DbSet<Product>  Products { get; set; }
        
    }
}
