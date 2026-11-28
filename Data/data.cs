using Microsoft.EntityFrameworkCore;
using royoroggersmack.Model;
using System.IO;

namespace royoroggersmack.Data
{
    public class data : DbContext
    {
        public DbSet<Tankning> Tankningar => Set<Tankning>();

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            string databasePath = @"D:\C#\royoroggersmack\Data\data.db";

            optionsBuilder.UseSqlite($"Data Source={databasePath}");
        }
    }
}