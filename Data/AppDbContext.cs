using Microsoft.EntityFrameworkCore;
using KT2.Models;

namespace KT2.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>(b =>
            {
                b.Property(p => p.Price).HasColumnType("decimal(18,2)");
                b.Property(p => p.Name).IsRequired().HasMaxLength(200);
            });
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "Iphone 15",
                    Price = 2000,
                    Stock = 50,
                    Description = "Điện thoại Apple"
                },
                new Product
                {
                    Id = 2,
                    Name = "Samsung S24",
                    Price = 1500,
                    Stock = 30,
                    Description = "Điện thoại Samsung"
                },
                new Product
                {
                    Id = 3,
                    Name = "Laptop Dell",
                    Price = 1800,
                    Stock = 10,
                    Description = "Laptop văn phòng"
                },
                new Product
                {
                    Id = 4,
                    Name = "AirPods Pro",
                    Price = 400,
                    Stock = 80,
                    Description = "Tai nghe Apple"
                },
                new Product
                {
                    Id = 5,
                    Name = "Sony A6400",
                    Price = 1100,
                    Stock = 25,
                    Description = "Máy ảnh Sony"
                }
            );
        }
    }
}
