using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using LetsReg.Server.Models;

namespace LetsReg.Server.Data
{
    public class WeatherDbContext : IdentityDbContext<ApplicationUser>
    {
        public WeatherDbContext(DbContextOptions<WeatherDbContext> options) : base(options)
        {
        }

        public DbSet<WeatherData> WeatherData { get; set; }
        public DbSet<City> Cities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<WeatherData>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.ApiId);
                entity.HasIndex(e => e.CityName);
                entity.HasIndex(e => e.LastUpdated);
            });

            modelBuilder.Entity<City>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.ApiId).IsUnique();
                entity.HasIndex(e => new { e.Name, e.Country });
                entity.HasIndex(e => e.IsActive);
                entity.HasIndex(e => e.LastUpdated);
            });
        }
    }
}
