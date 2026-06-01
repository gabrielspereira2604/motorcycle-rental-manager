using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MotorcycleRentalManager.Domain.Entities;
using MotorcycleRentalManager.Domain.Enums;

namespace MotorcycleRentalManager.Infrastructure.Persistence.Configurations;

public class DeliveryDriverConfiguration : IEntityTypeConfiguration<DeliveryDriver>
{
    public void Configure(EntityTypeBuilder<DeliveryDriver> builder)
    {
        builder.ToTable("delivery_drivers");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.Identifier)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(d => d.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(d => d.Cnpj)
            .IsRequired()
            .HasMaxLength(18);

        builder.Property(d => d.BirthDate)
            .IsRequired();

        builder.Property(d => d.DriverLicenseNumber)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(d => d.DriverLicenseType)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(d => d.DriverLicenseImageUrl)
            .HasMaxLength(500);

        builder.HasIndex(d => d.Cnpj).IsUnique();
        builder.HasIndex(d => d.DriverLicenseNumber).IsUnique();
        builder.HasIndex(d => d.Identifier).IsUnique();
    }
}
