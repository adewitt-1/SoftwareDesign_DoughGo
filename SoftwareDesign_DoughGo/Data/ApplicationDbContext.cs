using Microsoft.EntityFrameworkCore;
using SoftwareDesign_DoughGo.Models;

namespace SoftwareDesign_DoughGo.Data
{
    // USES SQLITE!
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Donut> Donuts { get; set; }
        public DbSet<Coffee> Coffees { get; set; }

        // DATABASE SEEDING - Alternative to hardcoding elsewhere!
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Donut>().HasData(
                new Donut { Id = 1, Name = "Classic", Description = "A classic donut", Price = 1.00m, ImageUrl = "", Calories = 250, IsVegan = false, IsServedWarm = true, DonutShape = "Ring" },
                new Donut { Id = 2, Name = "Chocolate", Description = "A chocolate donut", Price = 2.00m, ImageUrl = "", Calories = 300, IsVegan = false, IsServedWarm = true, DonutShape = "Ring" },
                new Donut { Id = 3, Name = "Boston Cream", Description = "A Boston cream donut", Price = 2.50m, ImageUrl = "", Calories = 350, IsVegan = false, IsServedWarm = false, DonutShape = "Long John" },
                new Donut { Id = 4, Name = "Glazed", Description = "A glazed donut", Price = 1.50m, ImageUrl = "", Calories = 200, IsVegan = false, IsServedWarm = true, DonutShape = "Ring" },
                new Donut { Id = 5, Name = "Vegan Delight", Description = "A vegan-friendly donut", Price = 3.00m, ImageUrl = "", Calories = 200, IsVegan = true, IsServedWarm = false, DonutShape = "Ring" },
                new Donut { Id = 6, Name = "Apple Fritter", Description = "A delicious apple fritter", Price = 2.75m, ImageUrl = "", Calories = 400, IsVegan = false, IsServedWarm = true, DonutShape = "Fritter" }
            );

            modelBuilder.Entity<Coffee>().HasData(
                new Coffee { Id = 1, Name = "Latte", Description = "A rich and creamy coffee", Price = 3.50m, ImageUrl = "", Calories = 150, IsCaffeinated = true, IsIced = false, AddedFlavor = "Vanilla" },
                new Coffee { Id = 2, Name = "Americano", Description = "A strong black coffee with water", Price = 2.75m, ImageUrl = "", Calories = 100, IsCaffeinated = true, IsIced = false, AddedFlavor = "None" },
                new Coffee { Id = 3, Name = "Mocha", Description = "A chocolate-flavored coffee", Price = 4.00m, ImageUrl = "", Calories = 200, IsCaffeinated = true, IsIced = false, AddedFlavor = "Chocolate" },
                new Coffee { Id = 4, Name = "Iced Coffee", Description = "A refreshing iced coffee", Price = 3.00m, ImageUrl = "", Calories = 120, IsCaffeinated = true, IsIced = true, AddedFlavor = "None" },
                new Coffee { Id = 5, Name = "Hazelnut Delight", Description = "A delightful hazelnut-flavored coffee", Price = 3.75m, ImageUrl = "", Calories = 180, IsCaffeinated = true, IsIced = false, AddedFlavor = "Hazelnut" },
                new Coffee { Id = 6, Name = "Decaf Coffee", Description = "A decaffeinated coffee option", Price = 2.50m, ImageUrl = "", Calories = 100, IsCaffeinated = false, IsIced = false, AddedFlavor = "None" }
            );
        }
    }
}