using Microsoft.EntityFrameworkCore;
using royoroggersmack.Models;

namespace royoroggersmack.Data
{
    internal class AppDb : DbContext
    {
        public DbSet<Fuels> Fuels => Set<Fuels>();
        public DbSet<Products> Products => Set<Products>();
        public DbSet<Sales> Sales => Set<Sales>();
        public DbSet<SaleItems> SaleItems => Set<SaleItems>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string databasePath = @"D:\C#\royoroggersmack\Data\data.db";
            optionsBuilder.UseSqlite($"Data Source={databasePath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Fuels>().HasData(
                new Fuels { Id = 1, Name = "E95", Price = 2.35f },
                new Fuels { Id = 2, Name = "E98", Price = 2.46f },
                new Fuels { Id = 3, Name = "Diesel", Price = 2.46f });
        }
    }
}