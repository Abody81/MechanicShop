using MechanicShop.Domain.Entities.Customers.Vehicles;
using MechanicShop.Domain.Entities.Customers.Vehicles.ValueObjects;
using MechanicShop.Domain.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MechanicShop.Infrastructure.Data.Configurations;

public class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
{
    public void Configure(EntityTypeBuilder<Vehicle> builder)
    {
        builder.ToTable("vehicles");

        builder.HasKey(v => v.Id).IsClustered();
        builder.Property(v => v.Id).ValueGeneratedNever();

        builder.Property(v => v.CustomerId).IsRequired();

        builder.ComplexProperty(v => v.VehicleSpecification, specBuilder =>
        {
            specBuilder.Property(s => s.Make)
                  .HasColumnName(nameof(VehicleSpecification.Make).ToSnakeCase())
                  .HasMaxLength(VehicleSpecification.MaxMakeNameLength)
                  .IsRequired();

            specBuilder.Property(s => s.Model)
                .HasColumnName(nameof(VehicleSpecification.Model).ToSnakeCase())
                .HasMaxLength(VehicleSpecification.MaxModelNameLength)
                .IsRequired();

            specBuilder.Property(s => s.Year)
                .HasColumnName(nameof(VehicleSpecification.Year).ToSnakeCase())
                .IsRequired();
        });

        builder.ComplexProperty(v => v.LicensePlate, Plate =>
        {
            Plate.Property(v => v.Value)
            .HasColumnName(nameof(LicensePlate).ToSnakeCase())
            .HasMaxLength(LicensePlate.MaxLicensePlateLength)
            .IsRequired();
        }).HasIndex(v => v.LicensePlate.Value);

        builder.HasOne(v => v.Customer)
            .WithMany(c => c.Vehicles)
            .HasForeignKey(v => v.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(v => v.Customer)
            .AutoInclude(false);
        
    }
}
