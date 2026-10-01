using Domain.Entities.Customers;
using MechanicShop.Application.Features.Customers;
using MechanicShop.Application.Features.Customers.Commands.UpdateCustomer;
using MechanicShop.Application.Features.Customers.DTOs;
using MechanicShop.Application.Features.Customers.Queries.GetCustomerById;
using MechanicShop.Domain.Entities.Customers.Vehicles.ValueObjects;
using MechanicShop.Domain.Results;
using MechanicShop.Domain.ValueObjects.Email;
using MechanicShop.Domain.ValueObjects.PersonName;
using MechanicShop.Domain.ValueObjects.PhoneNumber;
using Microsoft.EntityFrameworkCore;

namespace MechanicShop.Application.UnitTests.Features.Customers.Commands;

[Collection("DockerWebAppFactoryCollection")]
public class UpdateCustomerHandlerTests(DockerWebAppFactory factory) : IClassFixture<DockerWebAppFactory>, IAsyncLifetime
{
    public enum InvalidCustomerField
    {
        EmptyFirstName,
        EmptyLastName,
        EmptyPhoneNumber,
        InvalidPhoneNumber,
        EmptyEmail,
        InvalidEmail
    }

    public enum InvalidVehicleField
    {
        EmptyMake,
        InvalidYear,
        InvalidLicensePlate,
        EmptyLicensePlate
    }


    [Fact]
    public async Task UpdateCustomer_SuccessTest()
    {
        var newCustomer = await CustomerFactory.SeedCustomerAsync(factory, CustomerFactory.CreateCustomer());

        var vehiclesList = newCustomer.Vehicles.ToList();

        using var Scope = factory.CreateSubcutaneousScope();

        var vehicleCommand = new List<UpdateVehicleCommand>()
        {
            new(vehiclesList[0].Id, vehiclesList[0].VehicleSpecification.Make,
            vehiclesList[0].VehicleSpecification.Model, vehiclesList[0].VehicleSpecification.Year ,vehiclesList[0].LicensePlate.Value),

            new(vehiclesList[1].Id, vehiclesList[1].VehicleSpecification.Make,
            "Optima" ,2020, "ABC-1234"),

            new(null, "BYD", "N10", 2026, "XYZ-999"),
        };

        var updateCommand = new UpdateCustomerCommand(newCustomer.Id,
        "Omar",
        "Mustafa",
        "0771122334",
        "ali123@Localhost",
        vehicleCommand);

        var result = await Scope.Mediator.Send(updateCommand);

        Assert.True(result.IsSuccess);

        var updatedCustomer = await Scope.DbContext.Customers.Include(c => c.Vehicles)
        .AsNoTracking()
        .SingleAsync(c => c.Id == newCustomer.Id);

        Assert.Equal(newCustomer.Id, updatedCustomer.Id);
        Assert.Equal("Omar", updatedCustomer.Name.FirstName);
        Assert.Equal("Mustafa", updatedCustomer.Name.LastName);
        Assert.Equal("0771122334", updatedCustomer.Phone.Value);
        Assert.Equal("ali123@Localhost", updatedCustomer.Email.Value);

        var updatedVehiclesList = updatedCustomer.Vehicles.ToList();

        Assert.Equal(3, updatedVehiclesList.Count);

        var firstVehicle = Assert.Single(updatedVehiclesList, vehicle => vehicle.Id == vehiclesList[0].Id);
        Assert.Equal(vehiclesList[0].VehicleSpecification.Make, firstVehicle.VehicleSpecification.Make);
        Assert.Equal(vehiclesList[0].VehicleSpecification.Model, firstVehicle.VehicleSpecification.Model);
        Assert.Equal(vehiclesList[0].VehicleSpecification.Year, firstVehicle.VehicleSpecification.Year);
        Assert.Equal(vehiclesList[0].LicensePlate.Value, firstVehicle.LicensePlate.Value);

        var secondVehicle = Assert.Single(updatedVehiclesList, vehicle => vehicle.Id == vehiclesList[1].Id);
        Assert.Equal(vehiclesList[1].VehicleSpecification.Make, secondVehicle.VehicleSpecification.Make);
        Assert.Equal("Optima", secondVehicle.VehicleSpecification.Model);
        Assert.Equal(2020, secondVehicle.VehicleSpecification.Year);
        Assert.Equal("ABC-1234", secondVehicle.LicensePlate.Value);

        Assert.DoesNotContain(updatedVehiclesList,
            vehicle => vehicle.Id == vehiclesList[2].Id); // make sure list doesn't has a BMW car.

        var newVehicle = Assert.Single(updatedVehiclesList, vehicle => vehicle.VehicleSpecification.Make == "BYD");
        Assert.NotEqual(Guid.Empty, newVehicle.Id); // make sure BYD car has a guid id.
        Assert.Equal("N10", newVehicle.VehicleSpecification.Model);
        Assert.Equal(2026, newVehicle.VehicleSpecification.Year);
        Assert.Equal("XYZ-999", newVehicle.LicensePlate.Value);
    }

    [Fact]
    public async Task UpdateCustomer_ExistPhoneNumber_FailureTest()
    {
        const string existingPhoneNumber = "1122334455";

        await CustomerFactory.SeedCustomerAsync(
            factory,
            CustomerFactory.CreateCustomer(phoneNumber: existingPhoneNumber));

        var customer = await CustomerFactory.SeedCustomerAsync(factory, CustomerFactory.CreateCustomer());

        var keepVehicle = customer.Vehicles.First();

        using var scope = factory.CreateSubcutaneousScope();

        var updateCommand = CustomerFactory.Create_UpdateCustomerCommand(
            customer.Id,
            "Omar",
            "Mustafa",
            existingPhoneNumber,
            CustomerFactory.RandomEmail(),
            [CustomerFactory.ToUpdateCommand(keepVehicle)]);

        var result = await scope.Mediator.Send(updateCommand);

        Assert.True(result.IsFailure);
        Assert.Equal(CustomerAppErrors.PhoneNumberAlreadyExist, Assert.Single(result.Errors));

        var reloaded = await CustomerFactory.ReloadCustomerAsync(scope, customer.Id);

        CustomerFactory.AssertCustomerUnchanged(customer, reloaded);
    }

    [Fact]
    public async Task UpdateCustomer_ExistEmail_FailureTest()
    {
        string existingEmail = CustomerFactory.RandomEmail();

        await CustomerFactory.SeedCustomerAsync(
            factory,
            CustomerFactory.CreateCustomer(email: existingEmail));

        var customer = await CustomerFactory.SeedCustomerAsync(factory, CustomerFactory.CreateCustomer());

        var keepVehicle = customer.Vehicles.First();

        using var scope = factory.CreateSubcutaneousScope();

        var updateCommand = CustomerFactory.Create_UpdateCustomerCommand(
            customer.Id,
            "Omar",
            "Mustafa",
            CustomerFactory.RandomPhoneNumber(),
            existingEmail,
            [CustomerFactory.ToUpdateCommand(keepVehicle)]);

        var result = await scope.Mediator.Send(updateCommand);

        Assert.True(result.IsFailure);
        Assert.Equal(CustomerAppErrors.EmailAlreadyExist, Assert.Single(result.Errors));

        var reloaded = await CustomerFactory.ReloadCustomerAsync(scope, customer.Id);

        CustomerFactory.AssertCustomerUnchanged(customer, reloaded);
    }

    [Fact]
    public async Task UpdateCustomer_ExistVehicleLicensePlate_FailureTest()
    {
        const string existingLicensePlate = "A-1111A";

        await CustomerFactory.SeedCustomerAsync(
            factory,
            CustomerFactory.CreateCustomer(
                vehiclesDraft: CustomerFactory.CreateVehicleDraft("Toyota", "Camry", 2024, existingLicensePlate)));

        var customer = await CustomerFactory.SeedCustomerAsync(factory, CustomerFactory.CreateCustomer());

        var keepVehicle = customer.Vehicles.First();

        using var scope = factory.CreateSubcutaneousScope();

        var updateCommand = CustomerFactory.Create_UpdateCustomerCommand(
            customer.Id,
            "Omar",
            "Mustafa",
            CustomerFactory.RandomPhoneNumber(),
            CustomerFactory.RandomEmail(),
            [
                CustomerFactory.ToUpdateCommand(keepVehicle),
                new(null, "Toyota", "Camry", 2024, existingLicensePlate)
            ]);

        var result = await scope.Mediator.Send(updateCommand);

        Assert.True(result.IsFailure);

        var error = Assert.Single(result.Errors);

        Assert.Equal(CustomerAppErrors.LicensePlateAlreadyExistCode, error.ErrorCode);
        Assert.Equal(ErrorType.AlreadyExists, error.ErrorType);
        Assert.Contains(existingLicensePlate, (IEnumerable<string>)error.Metadata!["licensePlate"]);

        var reloaded = await CustomerFactory.ReloadCustomerAsync(scope, customer.Id);

        CustomerFactory.AssertCustomerUnchanged(customer, reloaded);
    }

    [Fact]
    public async Task UpdateCustomer_DuplicateLicensePlatesInSameRequest_FailureTest()
    {
        var customer = await CustomerFactory.SeedCustomerAsync(factory, CustomerFactory.CreateCustomer());

        using var scope = factory.CreateSubcutaneousScope();

        var updateCommand = CustomerFactory.Create_UpdateCustomerCommand(
            customer.Id,
            "Omar",
            "Mustafa",
            CustomerFactory.RandomPhoneNumber(),
            CustomerFactory.RandomEmail(),
            [
                new(null, "Toyota", "Camry", 2024, "A-1111A"),
                new(null, "Nissan", "Sunny", 2022, "A-1111A")
            ]);

        var result = await scope.Mediator.Send(updateCommand);

        Assert.True(result.IsFailure);
        Assert.Equal(CustomerAppErrors.LicensePlateDuplicated, Assert.Single(result.Errors));

        var reloaded = await CustomerFactory.ReloadCustomerAsync(scope, customer.Id);

        CustomerFactory.AssertCustomerUnchanged(customer, reloaded);
    }

    [Fact]
    public async Task UpdateCustomer_WithoutVehicles_FailureTest()
    {
        var customer = await CustomerFactory.SeedCustomerAsync(factory, CustomerFactory.CreateCustomer());

        using var scope = factory.CreateSubcutaneousScope();

        var updateCommand = CustomerFactory.Create_UpdateCustomerCommand(
            customer.Id,
            "Omar",
            "Mustafa",
            CustomerFactory.RandomPhoneNumber(),
            CustomerFactory.RandomEmail(),
            Array.Empty<UpdateVehicleCommand>());

        var result = await scope.Mediator.Send(updateCommand);

        Assert.True(result.IsFailure);
        Assert.Equal(CustomerErrors.InvalidCustomerData, Assert.Single(result.Errors));

        var reloaded = await CustomerFactory.ReloadCustomerAsync(scope, customer.Id);

        CustomerFactory.AssertCustomerUnchanged(customer, reloaded);
    }

    [Fact]
    public async Task UpdateCustomer_InvalidId_FailureTest()
    {
        await CustomerFactory.SeedCustomerAsync(factory, CustomerFactory.CreateCustomer());

        using var scope = factory.CreateSubcutaneousScope();

        var updateCommand = new UpdateCustomerCommand(
            Guid.NewGuid(),
            "Omar",
            "Mustafa",
            CustomerFactory.RandomPhoneNumber(),
            CustomerFactory.RandomEmail(),
            [new(null, "Toyota", "Camry", 2024, CustomerFactory.RandomLicensePlate())]);

        var result = await scope.Mediator.Send(updateCommand);

        Assert.True(result.IsFailure);
        Assert.Equal(CustomerAppErrors.InvalidId, Assert.Single(result.Errors));

        var customerCount = await scope.DbContext.Customers.CountAsync();

        Assert.Equal(1, customerCount);
    }

    [Fact]
    public async Task UpdateCustomer_MultipleValidationErrors_FailureTest()
    {
        var customer = await CustomerFactory.SeedCustomerAsync(factory, CustomerFactory.CreateCustomer());

        using var scope = factory.CreateSubcutaneousScope();

        var updateCommand = CustomerFactory.Create_UpdateCustomerCommand(
            customer.Id,
            firstName: "",
            lastName: "Mustafa",
            phoneNumber: CustomerFactory.RandomPhoneNumber(),
            email: "",
            vehicleCommands: [new(null, "", "Camry", 2024, CustomerFactory.RandomLicensePlate())]);

        var result = await scope.Mediator.Send(updateCommand);

        Assert.True(result.IsFailure);

        var errorCodes = result.Errors.Select(e => e.ErrorCode).ToList();

        Assert.Equal(3, errorCodes.Count);
        Assert.Contains(PersonNameErrors.EmptyFirstName.ErrorCode, errorCodes);
        Assert.Contains(EmailErrors.EmailEmpty.ErrorCode, errorCodes);
        Assert.Contains(VehicleSpecificationErrors.EmptyMake.ErrorCode, errorCodes);

        var reloaded = await CustomerFactory.ReloadCustomerAsync(scope, customer.Id);

        CustomerFactory.AssertCustomerUnchanged(customer, reloaded);
    }

    [Theory]
    [InlineData(InvalidCustomerField.EmptyFirstName)]
    [InlineData(InvalidCustomerField.EmptyLastName)]
    [InlineData(InvalidCustomerField.EmptyPhoneNumber)]
    [InlineData(InvalidCustomerField.InvalidPhoneNumber)]
    [InlineData(InvalidCustomerField.EmptyEmail)]
    [InlineData(InvalidCustomerField.InvalidEmail)]
    public async Task UpdateCustomer_InvalidCustomerFields_FailureTest(InvalidCustomerField field)
    {
        var customer = await CustomerFactory.SeedCustomerAsync(factory, CustomerFactory.CreateCustomer());

        var keepVehicle = customer.Vehicles.First();

        using var scope = factory.CreateSubcutaneousScope();

        var randomPhoneNumber = CustomerFactory.RandomPhoneNumber();
        var randomEmail = CustomerFactory.RandomEmail();

        var (updateCommand, expectedError) = field switch
        {
            InvalidCustomerField.EmptyFirstName => (
                CustomerFactory.Create_UpdateCustomerCommand(customer.Id, "", "Mustafa", randomPhoneNumber, randomEmail, [CustomerFactory.ToUpdateCommand(keepVehicle)]),
                PersonNameErrors.EmptyFirstName),

            InvalidCustomerField.EmptyLastName => (
                CustomerFactory.Create_UpdateCustomerCommand(customer.Id, "Omar", "", randomPhoneNumber, randomEmail, [CustomerFactory.ToUpdateCommand(keepVehicle)]),
                PersonNameErrors.EmptyLastName),

            InvalidCustomerField.EmptyPhoneNumber => (
                CustomerFactory.Create_UpdateCustomerCommand(customer.Id, "Omar", "Mustafa", "", randomEmail, [CustomerFactory.ToUpdateCommand(keepVehicle)]),
                PhoneNumberErrors.EmptyPhoneNumber),

            InvalidCustomerField.InvalidPhoneNumber => (
                CustomerFactory.Create_UpdateCustomerCommand(customer.Id, "Omar", "Mustafa", "abcdefghijk", randomEmail, [CustomerFactory.ToUpdateCommand(keepVehicle)]),
                PhoneNumberErrors.InvalidPhoneNumber),

            InvalidCustomerField.EmptyEmail => (
                CustomerFactory.Create_UpdateCustomerCommand(customer.Id, "Omar", "Mustafa", randomPhoneNumber, "", [CustomerFactory.ToUpdateCommand(keepVehicle)]),
                EmailErrors.EmailEmpty),

            _ => (
                CustomerFactory.Create_UpdateCustomerCommand(customer.Id, "Omar", "Mustafa", randomPhoneNumber, "not-an-email", [CustomerFactory.ToUpdateCommand(keepVehicle)]),
                EmailErrors.EmailInvalid)
        };

        var result = await scope.Mediator.Send(updateCommand);

        Assert.True(result.IsFailure);
        Assert.Equal(expectedError, Assert.Single(result.Errors));

        var reloaded = await CustomerFactory.ReloadCustomerAsync(scope, customer.Id);

        CustomerFactory.AssertCustomerUnchanged(customer, reloaded);
    }

    [Theory]
    [InlineData(InvalidVehicleField.EmptyMake)]
    [InlineData(InvalidVehicleField.InvalidYear)]
    [InlineData(InvalidVehicleField.InvalidLicensePlate)]
    [InlineData(InvalidVehicleField.EmptyLicensePlate)]
    public async Task UpdateCustomer_InvalidVehicleFields_FailureTest(InvalidVehicleField field)
    {
        var customer = await CustomerFactory.SeedCustomerAsync(factory, CustomerFactory.CreateCustomer());

        using var scope = factory.CreateSubcutaneousScope();

        var randomPhoneNumber = CustomerFactory.RandomPhoneNumber();
        var randomEmail = CustomerFactory.RandomEmail();
        var randomLicensePlate = CustomerFactory.RandomLicensePlate();

        var (updateCommand, expectedError) = field switch
        {
            InvalidVehicleField.EmptyMake => (
                CustomerFactory.Create_UpdateCustomerCommand(customer.Id, "Omar", "Mustafa", randomPhoneNumber, randomEmail, [new(null, "", "Camry", 2024, randomLicensePlate)]),
                VehicleSpecificationErrors.EmptyMake),

            InvalidVehicleField.InvalidYear => (
                CustomerFactory.Create_UpdateCustomerCommand(customer.Id, "Omar", "Mustafa", randomPhoneNumber, randomEmail, [new(null, "Toyota", "Camry", 1800, randomLicensePlate)]),
                VehicleSpecificationErrors.InvalidYear),

            InvalidVehicleField.InvalidLicensePlate => (
                CustomerFactory.Create_UpdateCustomerCommand(customer.Id, "Omar", "Mustafa", randomPhoneNumber, randomEmail, [new(null, "Toyota", "Camry", 2024, "A*1111B")]),
                LicensePlateErrors.InvalidLicensePlate),

            _ => (
                CustomerFactory.Create_UpdateCustomerCommand(customer.Id, "Omar", "Mustafa", randomPhoneNumber, randomEmail, [new(null, "Toyota", "Camry", 2024, "")]),
                LicensePlateErrors.EmptyLicensePlate)
        };

        var result = await scope.Mediator.Send(updateCommand);

        Assert.True(result.IsFailure);
        Assert.Equal(expectedError, Assert.Single(result.Errors));

        var reloaded = await CustomerFactory.ReloadCustomerAsync(scope, customer.Id);

        CustomerFactory.AssertCustomerUnchanged(customer, reloaded);
    }

    [Fact]
    public async Task UpdateCustomer_VehicleIdBelongsToAnotherCustomer_FailureTest()
    {
        var otherCustomer = await CustomerFactory.SeedCustomerAsync(factory, CustomerFactory.CreateCustomer());

        var customer = await CustomerFactory.SeedCustomerAsync(factory, CustomerFactory.CreateCustomer());

        var foreignVehicle = otherCustomer.Vehicles.First();
        var keepVehicle = customer.Vehicles.First();

        using var scope = factory.CreateSubcutaneousScope();

        var updateCommand = CustomerFactory.Create_UpdateCustomerCommand(
            customer.Id,
            "Omar",
            "Mustafa",
            CustomerFactory.RandomPhoneNumber(),
            CustomerFactory.RandomEmail(),
            [CustomerFactory.ToUpdateCommand(keepVehicle), CustomerFactory.ToUpdateCommand(foreignVehicle)]);

        var result = await scope.Mediator.Send(updateCommand);

        Assert.True(result.IsFailure);

        var error = Assert.Single(result.Errors);

        Assert.Equal(ErrorType.NotFound, error.ErrorType);
        Assert.Equal(CustomerErrors.VehicleNotFound(foreignVehicle.Id).ErrorCode, error.ErrorCode);
        Assert.Equal(foreignVehicle.Id, Assert.IsType<Guid>(error.Metadata!["VehicleId"]));

        var reloaded = await CustomerFactory.ReloadCustomerAsync(scope, customer.Id);

        CustomerFactory.AssertCustomerUnchanged(customer, reloaded);
    }

    [Fact]
    public async Task UpdateCustomer_KeepOwnPhoneAndEmail_SuccessTest()
    {
        var customer = await CustomerFactory.SeedCustomerAsync(factory, CustomerFactory.CreateCustomer());

        var keepVehicle = customer.Vehicles.First();

        using var scope = factory.CreateSubcutaneousScope();

        var updateCommand = CustomerFactory.Create_UpdateCustomerCommand(
            customer.Id,
            "Omar",
            "Mustafa",
            customer.Phone.Value,
            customer.Email.Value,
            [CustomerFactory.ToUpdateCommand(keepVehicle)]);

        var result = await scope.Mediator.Send(updateCommand);

        CustomerFactory.AssertSucceeded(result);

        var reloaded = await CustomerFactory.ReloadCustomerAsync(scope, customer.Id);

        Assert.Equal(customer.Phone.Value, reloaded.Phone.Value);
        Assert.Equal(customer.Email.Value, reloaded.Email.Value);
        Assert.Equal("Omar", reloaded.Name.FirstName);
        Assert.Equal("Mustafa", reloaded.Name.LastName);

        var vehicle = Assert.Single(reloaded.Vehicles);

        Assert.Equal(keepVehicle.Id, vehicle.Id);
        Assert.Equal(keepVehicle.LicensePlate.Value, vehicle.LicensePlate.Value);
    }

    [Fact]
    public async Task UpdateCustomer_OmittedVehiclesAreDeleted_SuccessTest()
    {
        var customer = await CustomerFactory.SeedCustomerAsync(factory, CustomerFactory.CreateCustomer());

        var vehicles = customer.Vehicles.ToList();
        var keepVehicle = vehicles[1];

        using var scope = factory.CreateSubcutaneousScope();

        var updateCommand = CustomerFactory.Create_UpdateCustomerCommand(
            customer.Id,
            "Omar",
            "Mustafa",
            CustomerFactory.RandomPhoneNumber(),
            CustomerFactory.RandomEmail(),
            [new(keepVehicle.Id, "Mazda", "CX5", 2021, "NEW-1234")]);

        var result = await scope.Mediator.Send(updateCommand);

        CustomerFactory.AssertSucceeded(result);

        var reloaded = await CustomerFactory.ReloadCustomerAsync(scope, customer.Id);

        var vehicle = Assert.Single(reloaded.Vehicles);

        Assert.Equal(keepVehicle.Id, vehicle.Id);
        Assert.Equal("Mazda", vehicle.VehicleSpecification.Make);
        Assert.Equal("CX5", vehicle.VehicleSpecification.Model);
        Assert.Equal(2021, vehicle.VehicleSpecification.Year);
        Assert.Equal("NEW-1234", vehicle.LicensePlate.Value);

        var vehicleIdsInDb = await scope.DbContext.Vehicles
        .AsNoTracking()
        .Select(v => v.Id)
        .ToListAsync();

        Assert.Equal(keepVehicle.Id, Assert.Single(vehicleIdsInDb));
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public Task InitializeAsync() => factory.ResetDatabaseAsync();

}
