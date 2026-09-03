using MechanicShop.Application.Features.Customers.Commands.CreateCustomer;
using NanoidDotNet;

namespace MechanicShop.Application.UnitTests.Features.Customers.Commands;

public static class CustomerFactory
{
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
                new ("Toyota", "Camry", 2023, "12345-A"),
                new ("Nissan", "Sunny", 2020, "19321-C")
            };

        return new CreateCustomerCommand(
            firstName,
            lastName,
            phoneNumber ?? Nanoid.Generate(Nanoid.Alphabets.Digits, 11),
            email ?? $"{Nanoid.Generate(Nanoid.Alphabets.LettersAndDigits)}@Localhost",
            effectiveVehicles);
    }

}
