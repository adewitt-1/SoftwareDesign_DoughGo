using Microsoft.EntityFrameworkCore;
using SoftwareDesign_DoughGo.Models;

namespace SoftwareDesign_DoughGo.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Donut> Donuts { get; set; }
        public DbSet<Coffee> Coffees { get; set; }
    }
}