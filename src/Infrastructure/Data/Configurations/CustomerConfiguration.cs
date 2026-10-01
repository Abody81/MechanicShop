using MechanicShop.Domain.Entities.Customers;
using MechanicShop.Domain.Extensions;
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
        builder.ToTable("customers");

        builder.HasKey(c => c.Id).IsClustered();
        builder.Property(c =>c.Id).ValueGeneratedNever();

        builder.ComplexProperty(c => c.Name, nameBuilder =>
        {
            nameBuilder.Property(n => n.FirstName)
                .HasColumnName(nameof(PersonName.FirstName).ToSnakeCase())
                .HasMaxLength(PersonName.MaxLastNameLength)
                .IsRequired();

            nameBuilder.Property(n => n.LastName)
                .HasColumnName(nameof(PersonName.LastName).ToSnakeCase())
                .HasMaxLength(PersonName.MaxLastNameLength)
                .IsRequired();

        }).HasIndex(c => new { c.Name.FirstName, c.Name.LastName });


        builder.ComplexProperty(c => c.Phone, phone =>
        {
            phone.Property(e => e.Value)
            .HasColumnName(nameof(PhoneNumber).ToSnakeCase())
            .HasMaxLength(PhoneNumber.MaxPhoneNumberLength)
            .IsRequired();

        }).HasIndex(p => p.Phone.Value).IsUnique();;
            
        builder.ComplexProperty(c => c.Email, email =>
        {
            email.Property(e => e.Value)
            .HasColumnName(nameof(Email).ToSnakeCase())
            .HasMaxLength(Email.MaxLength)
            .IsRequired();

        }).HasIndex(c => c.Email.Value).IsUnique();

        builder.HasMany(c => c.Vehicles)
            .WithOne(v => v.Customer)
            .HasForeignKey(v => v.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);


        builder.Navigation(c => c.Vehicles)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}