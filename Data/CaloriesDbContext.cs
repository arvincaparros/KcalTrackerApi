using CaloriesTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace CaloriesTracker.Data
{
    public class CaloriesDbContext : DbContext
    {
        public CaloriesDbContext(DbContextOptions<CaloriesDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<FoodEntry> FoodEntries { get; set; }
    }
}
