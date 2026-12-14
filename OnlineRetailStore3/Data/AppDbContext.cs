using Microsoft.EntityFrameworkCore;
using OnlineRetailStore3.Models;
using System;
namespace OnlineRetailStore3.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new Category 
                { 
                    CategoryId = 1, 
                    CategoryName = "Electronics", 
                    Description = "Smartphones, laptops, and electronic gadgets",
                    IsActive = true,
                    CreatedAt = new DateTime(2026, 1, 1)
                },
                new Category 
                { 
                    CategoryId = 2, 
                    CategoryName = "Clothing", 
                    Description = "Men's and women's fashion and apparel",
                    IsActive = true,
                    CreatedAt = new DateTime(2026, 1, 1)
                },
                new Category 
                { 
                    CategoryId = 3, 
                    CategoryName = "Books", 
                    Description = "Educational books, novels, and magazines",
                    IsActive = true,
                    CreatedAt = new DateTime(2026, 1, 1)
                },
                new Category 
                { 
                    CategoryId = 4, 
                    CategoryName = "Home & Kitchen", 
                    Description = "Furniture, cookware, and home appliances",
                    IsActive = true,
                    CreatedAt = new DateTime(2026, 1, 1)
                },
                new Category 
                { 
                    CategoryId = 5, 
                    CategoryName = "Sports & Outdoors", 
                    Description = "Fitness equipment, sportswear, and camping gear",
                    IsActive = true,
                    CreatedAt = new DateTime(2026, 1, 1)
                }
            );
            modelBuilder.Entity<Product>().HasData(
                new Product 
                { 
                    ProductId = 1, 
                    ProductName = "Wireless Bluetooth Headphones", 
                    Description = "Noise-cancelling over-ear headphones with 30-hour battery life", 
                    Price = 89.99m, 
                    StockQuantity = 50, 
                    ImageUrl = "https://m.media-amazon.com/images/I/61RahTQtAqL.jpg", 
                    IsActive = true, 
                    CreatedAt = new DateTime(2026, 1, 1), 
                    CategoryId = 1 
                },
                new Product 
                { 
                    ProductId = 2, 
                    ProductName = "Men's Cotton T-Shirt", 
                    Description = "100% organic cotton crew neck t-shirt", 
                    Price = 19.50m, 
                    StockQuantity = 120, 
                    ImageUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRyV64CNojHOPCscl0VhyJXPI8gn86pYezWxLzujDyGs62fi3tMEDEAGV8&s=10", 
                    IsActive = true, 
                    CreatedAt = new DateTime(2026, 1, 1), 
                    CategoryId = 2 
                },
                new Product 
                { 
                    ProductId = 3, 
                    ProductName = "Clean Code Programming Book", 
                    Description = "A Handbook of Agile Software Craftsmanship", 
                    Price = 35.00m, 
                    StockQuantity = 30, 
                    ImageUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQ79HboNiIxdRCkJ9nCgH6jdaC5o9Y_Sbvln6rw_lUpWA&s", 
                    IsActive = true, 
                    CreatedAt = new DateTime(2026, 1, 1), 
                    CategoryId = 3 
                },
                new Product 
                { 
                    ProductId = 4, 
                    ProductName = "Stainless Steel Coffee Maker", 
                    Description = "12-cup programmable drip coffee maker", 
                    Price = 65.00m, 
                    StockQuantity = 25, 
                    ImageUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTv9rUTEKwKGZzH0jXLphgT3SJbrOivnGrTs_GtaTPwZw&s=10", 
                    IsActive = true, 
                    CreatedAt = new DateTime(2026, 1, 1), 
                    CategoryId = 4 
                },
                new Product 
                { 
                    ProductId = 5, 
                    ProductName = "Non-Slip Yoga Mat", 
                    Description = "Eco-friendly exercise mat with carrying strap", 
                    Price = 24.99m, 
                    StockQuantity = 80, 
                    ImageUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSqFqo5XOwuAvDYt3UYCobIy2Sk4qL4VyLvqUsoRLM3qmdM10wc8wzCSZQ&s=10", 
                    IsActive = true, 
                    CreatedAt = new DateTime(2026, 1, 1), 
                    CategoryId = 5 
                }
            );

            modelBuilder.Entity<Role>().HasData(
                new Role
                {
                    RoleId = 1,
                    RoleName = "Admin",
                    CreatedAt = new DateTime(2026, 1, 1)
                },
                new Role
                {
                    RoleId = 2,
                    RoleName = "Customer",
                    CreatedAt = new DateTime(2026, 1, 1)
                }
            );
            base.OnModelCreating(modelBuilder);
        }
    }
}
