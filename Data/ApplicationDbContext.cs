using GBC_Travel.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GBC_Travel.Data;

public class ApplicationDbContext : IdentityDbContext<IdentityUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Flight> Flights => Set<Flight>();
    public DbSet<Hotel> Hotels => Set<Hotel>();
    public DbSet<CarRental> CarRentals => Set<CarRental>();
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);   // required: configures the Identity tables

        // Booking relationships.
        // A listing that has bookings cannot be deleted (Restrict) - the controllers show a friendly message instead.
        modelBuilder.Entity<Booking>(b =>
        {
            b.Property(x => x.ServiceType).HasConversion<string>().HasMaxLength(20);

            b.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            b.HasOne(x => x.Flight).WithMany().HasForeignKey(x => x.FlightId).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.Hotel).WithMany().HasForeignKey(x => x.HotelId).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(x => x.CarRental).WithMany().HasForeignKey(x => x.CarRentalId).OnDelete(DeleteBehavior.Restrict);

            b.HasIndex(x => x.UserId);
        });

        // Seed data (applied through migrations)
        modelBuilder.Entity<Flight>().HasData(SeedData.Flights);
        modelBuilder.Entity<Hotel>().HasData(SeedData.Hotels);
        modelBuilder.Entity<CarRental>().HasData(SeedData.CarRentals);
    }
}
