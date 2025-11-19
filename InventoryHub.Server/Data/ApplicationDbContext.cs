using InventoryHub.Server.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventoryHub.Server.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<CartItem> CartItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Sku = "SKU-001", Name = "Laptop", UnitPrice = 999.99m, StockQuantity = 50 },
                new Product { Id = 2, Sku = "SKU-002", Name = "Mouse", UnitPrice = 29.99m, StockQuantity = 100 },
                new Product { Id = 3, Sku = "SKU-003", Name = "Keyboard", UnitPrice = 79.99m, StockQuantity = 75 },
                new Product { Id = 4, Sku = "SKU-004", Name = "Monitor", UnitPrice = 199.99m, StockQuantity = 30 },
                new Product { Id = 5, Sku = "SKU-005", Name = "Headset", UnitPrice = 59.99m, StockQuantity = 60 }
            );
        }
    }
}
