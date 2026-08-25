using MechanicShop.Domain.Entities.Customers;
using MechanicShop.Domain.ValueObjects.Email;
using MechanicShop.Domain.ValueObjects.PersonName;
using MechanicShop.Domain.ValueObjects.PhoneNumber;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MechanicShop.Infrastructure.Data.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");

        builder.HasKey(c => c.Id).IsClustered();

        builder.ComplexProperty(c => c.Name, nameBuilder =>
        {
            nameBuilder.Property(n => n.FirstName)
                .HasColumnName(nameof(PersonName.FirstName))
                .HasMaxLength(PersonName.MaxLastNameLength)
                .IsRequired();

            nameBuilder.Property(n => n.LastName)
                .HasColumnName(nameof(PersonName.LastName))
                .HasMaxLength(PersonName.MaxLastNameLength)
                .IsRequired();

        }).HasIndex(c => new { c.Name.FirstName, c.Name.LastName });


        builder.Property(c => c.Phone)
            .HasConversion(
                phone => phone.Value,
                value => PhoneNumber.FromPersistence(value))
            .HasColumnName(nameof(Customer.Phone))
            .HasMaxLength(PhoneNumber.MaxPhoneNumberLength)
            .IsRequired();


        builder.Property(c => c.Email)
            .HasConversion(
                email => email.Value,
                value => Email.FromPersistence(value))
            .HasColumnName(nameof(Customer.Email))
            .HasMaxLength(Email.MaxLength)
            .IsRequired();


        builder.HasMany(c => c.Vehicles)
            .WithOne(v => v.Customer)
            .HasForeignKey(v => v.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);


        builder.Navigation(c => c.Vehicles)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}