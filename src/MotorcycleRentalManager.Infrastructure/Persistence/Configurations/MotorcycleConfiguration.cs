using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MotorcycleRentalManager.Domain.Entities;

namespace MotorcycleRentalManager.Infrastructure.Persistence.Configurations;

public class MotorcycleConfiguration : IEntityTypeConfiguration<Motorcycle>
{
    public void Configure(EntityTypeBuilder<Motorcycle> builder)
    {
        builder.ToTable("motorcycles");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Identifier)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(m => m.Year)
            .IsRequired();

        builder.Property(m => m.Model)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(m => m.LicensePlate)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasIndex(m => m.LicensePlate).IsUnique();
        builder.HasIndex(m => m.Identifier).IsUnique();
    }
}
