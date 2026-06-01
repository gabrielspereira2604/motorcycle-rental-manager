using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MotorcycleRentalManager.Domain.Entities;

namespace MotorcycleRentalManager.Infrastructure.Persistence.Configurations;

public class RentalConfiguration : IEntityTypeConfiguration<Rental>
{
    public void Configure(EntityTypeBuilder<Rental> builder)
    {
        builder.ToTable("rentals");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Identifier)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(r => r.Plan).IsRequired();
        builder.Property(r => r.DailyRate).HasPrecision(10, 2).IsRequired();
        builder.Property(r => r.StartDate).IsRequired();
        builder.Property(r => r.EndDate).IsRequired();
        builder.Property(r => r.ExpectedEndDate).IsRequired();
        builder.Property(r => r.ReturnDate);

        builder.HasIndex(r => r.Identifier).IsUnique();

        builder.HasOne<Motorcycle>()
            .WithMany()
            .HasForeignKey(r => r.MotorcycleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<DeliveryDriver>()
            .WithMany()
            .HasForeignKey(r => r.DeliveryDriverId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
