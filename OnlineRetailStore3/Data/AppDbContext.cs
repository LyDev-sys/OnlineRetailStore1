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
    }
}
