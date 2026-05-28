using Microsoft.EntityFrameworkCore;
using FurnitureShop.Shared.Models;
using FurnitureShop.Server.Services;

namespace FurnitureShop.Server.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Furniture> Furnitures { get; set; }
        public DbSet<User> Users { get; set; }

        public AppDbContext() { }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite("Data Source=furniture.db");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            string hashedPassword = PasswordHasher.HashPassword("admin123");

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    PasswordHash = hashedPassword,
                    Role = "admin"
                }
            );
        }
    }
}