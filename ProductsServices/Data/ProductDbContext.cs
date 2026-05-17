using Microsoft.EntityFrameworkCore;
using ProductsServices.Entities;

namespace ProductsServices.Data
{
    public class ProductDbContext(DbContextOptions<ProductDbContext> options) : DbContext(options)
    {
        public DbSet<Product> Products { get; set; }
    }
}
