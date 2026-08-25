using MechanicShop.Domain.Entities.Customers.Vehicles;
using MechanicShop.Domain.Entities.Customers.Vehicles.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MechanicShop.Infrastructure.Data.Configurations;

public class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
{
    public void Configure(EntityTypeBuilder<Vehicle> builder)
    {
        builder.ToTable("Vehicles");

        builder.HasKey(v => v.Id).IsClustered();

        builder.Property(v => v.CustomerId).IsRequired();

        builder.ComplexProperty(v => v.VehicleSpecification, specBuilder =>
        {
            specBuilder.Property(s => s.Make)
                  .HasColumnName(nameof(VehicleSpecification.Make))
                  .HasMaxLength(VehicleSpecification.MaxMakeNameLength)
                  .IsRequired();

            specBuilder.Property(s => s.Model)
                .HasColumnName(nameof(VehicleSpecification.Model))
                .HasMaxLength(VehicleSpecification.MaxModelNameLength)
                .IsRequired();

            specBuilder.Property(s => s.Year)
                .HasColumnName(nameof(VehicleSpecification.Year))
                .IsRequired();
        });

        builder.Property(v => v.LicensePlate)
            .HasConversion(
                plate => plate.Value,
                value => LicensePlate.FromPersistence(value))
            .HasColumnName(nameof(Vehicle.LicensePlate))
            .HasMaxLength(LicensePlate.MaxLicensePlateLength)
            .IsRequired();

        builder.HasIndex(v => v.LicensePlate)
        .IsUnique();

        builder.HasOne(v => v.Customer)
            .WithMany(c => c.Vehicles)
            .HasForeignKey(v => v.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(v => v.Customer)
            .AutoInclude(false);
        
    }
}
