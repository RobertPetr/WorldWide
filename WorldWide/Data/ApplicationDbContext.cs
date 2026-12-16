using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WorldWide.Models;

namespace WorldWide.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{

    public DbSet<Trip> Trips { get; set; }

    public DbSet<Country> Countries { get; set; }
    public DbSet<City> Cities { get; set; }
    public DbSet<Place> Places { get; set; }
    
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Country -> Cities
        builder.Entity<City>()
            .HasOne(c => c.Country)
            .WithMany(c => c.Cities)
            .HasForeignKey(c => c.CountryId)
            .OnDelete(DeleteBehavior.Restrict);

        // City -> Places
        builder.Entity<Place>()
            .HasOne(p => p.City)
            .WithMany(c => c.Places)
            .HasForeignKey(p => p.CityId)
            .OnDelete(DeleteBehavior.Restrict);
        
        // // Review -> Places
        // builder.Entity<Review>()
        //     .HasOne(r => r.)
        //     .WithMany(c => c.Places)
        //     .HasForeignKey(p => p.CityId)
        //     .OnDelete(DeleteBehavior.Restrict);
    }
}