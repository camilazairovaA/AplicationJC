using AplicationJC.Areas.Admin.Models;
using AplicationJC.Models;
using Microsoft.EntityFrameworkCore;


namespace AplicationJC.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Slider> Sliders { get; set; }
    }
}