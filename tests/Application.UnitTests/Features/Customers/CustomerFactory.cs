using MechanicShop.Application.Features.Customers.Commands.CreateCustomer;
using MechanicShop.Application.Features.Customers.Commands.UpdateCustomer;
using MechanicShop.Application.Features.Customers.DTOs;
using MechanicShop.Domain.Entities.Customers;
using MechanicShop.Domain.Entities.Customers.Vehicles;
using MechanicShop.Domain.Entities.Customers.Vehicles.ValueObjects;
using MechanicShop.Domain.Results;
using MechanicShop.Domain.ValueObjects.Email;
using MechanicShop.Domain.ValueObjects.PersonName;
using MechanicShop.Domain.ValueObjects.PhoneNumber;
using Microsoft.EntityFrameworkCore;
using NanoidDotNet;

namespace MechanicShop.Application.UnitTests.Features.Customers.Commands;

public static class CustomerFactory 
{
    public static Customer CreateCustomer(string firstName = "Ali", string lastName = "Ahmed",
    string? phoneNumber = null, string? email = null, params VehicleDraft[] vehiclesDraft)
    {
        PersonName personName = PersonName.Create(firstName, lastName).Value;

        PhoneNumber phoneNumberVO = PhoneNumber.Create(phoneNumber ?? RandomPhoneNumber()).Value;

        Email emailVO = Email.Create(email ?? RandomEmail()).Value;

        var effectiveVehiclesDraft = vehiclesDraft is {Length: > 0} ? vehiclesDraft
        :
        [
            new (
                VehicleSpecification.Create("Toyota", "Camry", 2019).Value,
                LicensePlate.Create(RandomLicensePlate()).Value
            ),
             new (
                VehicleSpecification.Create("Nissan", "Sunny", 2010).Value,
                LicensePlate.Create(RandomLicensePlate()).Value
            ),
             new (
                VehicleSpecification.Create("BMW", "X5", 1990).Value,
                LicensePlate.Create(RandomLicensePlate()).Value
            ),
        ];
        
        return Customer.Create(
            personName,
            phoneNumberVO,
            emailVO,
            effectiveVehiclesDraft

        ).Value;
    }

    public static async Task<Customer> SeedCustomerAsync(DockerWebAppFactory factory, Customer customer)
    {
        using var scope = factory.CreateSubcutaneousScope();
        scope.DbContext.Customers.Add(customer);
        await scope.DbContext.SaveChangesAsync();
        return customer;
    }

    public static CreateCustomerCommand Create_CreateCustomerCommand(
    string firstName = "Ali",
    string lastName = "Ahmed",
    string? phoneNumber = null,
    string? email = null,
    params CreateVehicleCommand[] vehicleCommands)
    {
        var effectiveVehicles = vehicleCommands is { Length: > 0 }
            ? vehicleCommands
            : new CreateVehicleCommand[]
            {
                new ("Toyota", "Camry", 2023, RandomLicensePlate()),
                new ("Nissan", "Sunny", 2010, RandomLicensePlate())
            };

        return new CreateCustomerCommand(
            firstName,
            lastName,
            phoneNumber ?? RandomPhoneNumber(),
            email ?? $"{Nanoid.Generate(Nanoid.Alphabets.LettersAndDigits)}@Localhost",
            effectiveVehicles);
    }

    public static CreateCustomerCommand Create_CreateCustomerCommand_WithoutVehicles(
    string firstName = "Ali",
    string lastName = "Ahmed",
    string? phoneNumber = null,
    string? email = null,
    params CreateVehicleCommand[] vehicleCommands)
    {
        return new CreateCustomerCommand(
            firstName,
            lastName,
            phoneNumber ?? Nanoid.Generate(Nanoid.Alphabets.Digits, 11),
            email ?? $"{Nanoid.Generate(Nanoid.Alphabets.LettersAndDigits)}@Localhost",
            vehicleCommands);
    }

    public static UpdateCustomerCommand Create_UpdateCustomerCommand(
    Guid customerId,
    string firstName = "Ali",
    string lastName = "Ahmed",
    string? phoneNumber = null,
    string? email = null,
    params UpdateVehicleCommand[] vehicleCommands)
    {
        return new UpdateCustomerCommand(
            customerId,
            firstName,
            lastName,
            phoneNumber ?? RandomPhoneNumber(),
            email ?? RandomEmail(),
            vehicleCommands);
    }

    public static UpdateVehicleCommand ToUpdateCommand(Vehicle vehicle)
    => new(vehicle.Id,
        vehicle.VehicleSpecification.Make,
        vehicle.VehicleSpecification.Model,
        vehicle.VehicleSpecification.Year,
        vehicle.LicensePlate.Value);

    public static VehicleDraft CreateVehicleDraft(string make, string model, short year, string licensePlate)
    => new(VehicleSpecification.Create(make, model, year).Value,
        LicensePlate.Create(licensePlate).Value);

    public static async Task<Customer> ReloadCustomerAsync(TestScope scope, Guid customerId)
    => await scope.DbContext.Customers
    .Include(c => c.Vehicles)
    .AsNoTracking()
    .SingleAsync(c => c.Id == customerId);

    public static void AssertCustomerUnchanged(Customer seeded, Customer reloaded)
    {
        Assert.Equal(seeded.Id, reloaded.Id);
        Assert.Equal(seeded.Name.FirstName, reloaded.Name.FirstName);
        Assert.Equal(seeded.Name.LastName, reloaded.Name.LastName);
        Assert.Equal(seeded.Phone.Value, reloaded.Phone.Value);
        Assert.Equal(seeded.Email.Value, reloaded.Email.Value);

        var seededPlates = seeded.Vehicles.Select(v => v.LicensePlate.Value).OrderBy(p => p).ToList();
        var reloadedPlates = reloaded.Vehicles.Select(v => v.LicensePlate.Value).OrderBy(p => p).ToList();

        Assert.Equal(seededPlates, reloadedPlates);
    }

    public static void AssertSucceeded(Result result)
    => Assert.True(result.IsSuccess, $"Expected success but got: {DescribeErrors(result)}");

    private static string DescribeErrors(Result result)
    => string.Join(" | ", result.Errors.Select(e => $"{e.ErrorType}:{e.ErrorCode}"));

    public static string RandomPhoneNumber(short Length = 11)
    => Nanoid.Generate(Nanoid.Alphabets.Digits, Length);

    public static string RandomLicensePlate(short Length = 7)
    => Nanoid.Generate(Nanoid.Alphabets.LettersAndDigits, Length);

    public static string RandomEmail(short Length = 21)
    => $"{Nanoid.Generate(Nanoid.Alphabets.LettersAndDigits, Length)}@Localhost";


}
