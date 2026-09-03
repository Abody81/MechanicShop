using MechanicShop.Application.Features.Customers;
using MechanicShop.Application.Features.Customers.Commands.CreateCustomer;
using Mediator;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MechanicShop.Application.UnitTests.Features.Customers.Commands;

public class CreateCustomerHandlerTests(DockerWebAppFactory factory) : IClassFixture<DockerWebAppFactory>, IAsyncLifetime
{
    [Fact]
    public async Task CreateCustomer_SuccessTest()
    {
        using var scope = factory.CreateSubcutaneousScope();

        // Given
        var command = CustomerFactory.Create_CreateCustomerCommand();

        var result = await scope.Mediator.Send(command);

        Assert.True(result.IsSuccess);
        Assert.NotEqual(Guid.Empty, result.Value);

        var customer = await scope.DbContext.Customers
        .Include(c => c.Vehicles)
        .SingleAsync(c => c.Id == result.Value);

        Assert.Equal(customer.Id, result.Value);
        Assert.Equal(2, customer.Vehicles.Count);

        foreach (var vehicle in customer.Vehicles)
        {
            Assert.Equal(customer, vehicle.Customer);
        }
    }

    [Fact]
    public async Task CreateCustomer_ExistPhoneNumber_FailureTest()
    {
        string phoneNumber = "1122334455";

        using (var scope = factory.CreateSubcutaneousScope())
        {
            var command = CustomerFactory.Create_CreateCustomerCommand(phoneNumber: phoneNumber);

            var resultShouldSuccess = await scope.Mediator.Send(command);

            Assert.True(resultShouldSuccess.IsSuccess);
            Assert.NotEqual(Guid.Empty, resultShouldSuccess.Value);
        }

        using (var scope = factory.CreateSubcutaneousScope())
        {
            var command = CustomerFactory.Create_CreateCustomerCommand(phoneNumber: phoneNumber);

            var resultShouldFailure = await scope.Mediator.Send(command);

            Assert.False(resultShouldFailure.IsSuccess);
            Assert.Equal(CustomerAppErrors.PhoneNumberAlreadyExist, resultShouldFailure.Errors[0]);
        }
    }

    [Fact]
    public async Task CreateCustomer_ExistEmail_FailureTest()
    {
        string email = "ali123@Localhost";

        using (var scope = factory.CreateSubcutaneousScope())
        {
            var command = CustomerFactory.Create_CreateCustomerCommand(email: email);

            var resultShouldSuccess = await scope.Mediator.Send(command);

            Assert.True(resultShouldSuccess.IsSuccess);
            Assert.NotEqual(Guid.Empty, resultShouldSuccess.Value);
        }

        using (var scope = factory.CreateSubcutaneousScope())
        {
            var command = CustomerFactory.Create_CreateCustomerCommand(email: email);

            var resultShouldFailure = await scope.Mediator.Send(command);

            Assert.False(resultShouldFailure.IsSuccess);
            Assert.Equal(CustomerAppErrors.EmailAlreadyExist, resultShouldFailure.Errors[0]);
        }
    }

    [Fact]
    public async Task CreateCustomer_ExistVehicleLicensePlate_FailureTest()
    {
        var vehicleCommand = new CreateVehicleCommand("Toyota", "Camry", 2024, "A-1111A");

        using (var scope = factory.CreateSubcutaneousScope())
        {
            var command = CustomerFactory.Create_CreateCustomerCommand(vehicleCommands: vehicleCommand); ;

            var resultShouldSuccess = await scope.Mediator.Send(command);

            Assert.True(resultShouldSuccess.IsSuccess);
            Assert.NotEqual(Guid.Empty, resultShouldSuccess.Value);
        }

        using (var scope = factory.CreateSubcutaneousScope())
        {
            var command = CustomerFactory.Create_CreateCustomerCommand(vehicleCommands: vehicleCommand);

            var resultShouldFailure = await scope.Mediator.Send(command);

            Assert.False(resultShouldFailure.IsSuccess);
            Assert.Equal(CustomerAppErrors.LicensePlateAlreadyExistCode, resultShouldFailure.Errors[0].ErrorCode);
        }
    }

    [Fact]
    public async Task CreateCustomer_DuplicateLicensePlatesInSameRequest_FailureTest()
    {
        using var scope = factory.CreateSubcutaneousScope();

        var vehicle1 = new CreateVehicleCommand("Toyota", "Camry", 2024, "A-1111A");
        var vehicle2 = new CreateVehicleCommand("Nissan", "Sunny", 2022, "A-1111A");

        var command = CustomerFactory.Create_CreateCustomerCommand(vehicleCommands: [vehicle1, vehicle2]);

        var result = await scope.Mediator.Send(command);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(CustomerAppErrors.LicensePlateDuplicated, result.Errors[0]);
    }

    // [Fact]
    // public async Task CreateCustomer_WithoutVehicles_SuccessTest()
    // {
    //     using var scope = factory.CreateSubcutaneousScope();
    //     
    //     var command = CustomerFactory.Create_CreateCustomerCommand(vehicleCommands: []);

    //     // When
    //     var result = await scope.Mediator.Send(command);

    //     // Assert
    //     Assert.True(result.IsSuccess);
    //     Assert.NotEqual(Guid.Empty, result.Value);

    //     var customer = await scope.DbContext.Customers
    //         .Include(c => c.Vehicles)
    //         .SingleAsync(c => c.Id == result.Value);

    //     Assert.Empty(customer.Vehicles);
    // }


    public Task DisposeAsync() => Task.CompletedTask;

    public Task InitializeAsync() => factory.ResetDatabaseAsync();

}


// [Fact]
// public async Task Create_Customer_ExistEmail_FaluerTest()
// {    
//     // Given
//     var command = new CreateCustomerCommand(
//         "Aboyd",
//         "Mhmd",
//         "0781999009",   
//         "Ali@gmail.com",
//         new List<CreateVehicleCommand>()
//         {
//             new ("Toyota", "Camry", 2023, "52345-A"),
//             new ("Nissan", "Sunny", 2020, "99321-C")
//         }
//     );

//     // When
//     await using (var context = fixture.CreateContext())
//     {
//         var handler = new Handler(context);
//         var result = await handler.Handle(command, CancellationToken.None);

//         Assert.True(result.IsFailure);
//         Assert.Equal("Customer.Email.Exist", ResultFactory.GetErrorCode(result.Errors));
//     }
// }



