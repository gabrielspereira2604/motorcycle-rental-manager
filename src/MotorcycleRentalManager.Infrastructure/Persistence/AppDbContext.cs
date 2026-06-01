using Microsoft.EntityFrameworkCore;
using MotorcycleRentalManager.Domain.Entities;
using MotorcycleRentalManager.Infrastructure.Persistence.Configurations;

namespace MotorcycleRentalManager.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Motorcycle> Motorcycles => Set<Motorcycle>();
    public DbSet<DeliveryDriver> DeliveryDrivers => Set<DeliveryDriver>();
    public DbSet<Rental> Rentals => Set<Rental>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new MotorcycleConfiguration());
        modelBuilder.ApplyConfiguration(new DeliveryDriverConfiguration());
        modelBuilder.ApplyConfiguration(new RentalConfiguration());
    }
}
