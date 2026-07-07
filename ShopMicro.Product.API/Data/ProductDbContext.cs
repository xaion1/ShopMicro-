using Microsoft.EntityFrameworkCore;

namespace ShopMicro.Product.API.Data
{
    public class ProductDbContext : DbContext
    {
        public ProductDbContext(DbContextOptions<ProductDbContext> options)
            : base(options) { }

            public DbSet<Entities.Product> Products => Set<Entities.Product>();
            public DbSet<Entities.Category> Categories => Set<Entities.Category>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Entities.Category>().HasData(
                new Entities.Category { Id = 1, Name = "Elektronik" },
                new Entities.Category { Id = 2, Name = "Giyim" },
                new Entities.Category { Id = 3, Name = "Kitap" }
            );

          
            modelBuilder.Entity<Entities.Product>().HasData(
                new Entities.Product
                {
                    Id = 1,
                    Name = "Laptop",
                    Description = "Güçlü laptop",
                    Price = 25000,
                    Stock = 10,
                    CategoryId = 1,
                    ImageUrl = "https://picsum.photos/seed/laptop/400/300"
                },
                new Entities.Product
                {
                    Id = 2,
                    Name = "T-Shirt",
                    Description = "Pamuklu tişört",
                    Price = 299,
                    Stock = 50,
                    CategoryId = 2,
                    ImageUrl = "https://picsum.photos/seed/tshirt/400/300"
                },
                new Entities.Product
                {
                    Id = 3,
                    Name = "C# Kitabı",
                    Description = "C# öğren",
                    Price = 150,
                    Stock = 30,
                    CategoryId = 3,
                    ImageUrl = "https://picsum.photos/seed/book/400/300"
                }
            );
        }
    }
}
