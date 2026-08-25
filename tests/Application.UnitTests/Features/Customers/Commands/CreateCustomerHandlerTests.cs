using System.Threading.Tasks;
using MechanicShop.Application.Features.Customers.Commands.CreateCustomer;
using MechanicShop.Util.Tests;
using MechanicShop.Domain.Results;
using Microsoft.Build.Framework;


namespace MechanicShop.Application.UnitTests.Features.Customers.Commands;

public class CreateCustomerHandlerTests(TestDatabaseFixture fixture) : IClassFixture<TestDatabaseFixture>
{
    [Fact]
    public async Task Create_Customer_SucessTest()
    {    
        // Given
        var command = new CreateCustomerCommand(
            "Aboyd",
            "Mhmd",
            "07731799009",
            "Abody@gmail.com",
            new List<CreateVehicleCommand>()
            {
                new ("Toyota", "Camry", 2023, "12345-A"),
                new ("Nisaan", "Sunny", 2020, "19321-C")
            }
        );

        // When
        await using (var context = fixture.CreateContext())
        {
            var handler = new Handler(context);
            var result = await handler.Handle(command, CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.NotEqual(Guid.Empty, result.Value);
        }
    }

    [Fact]
    public async Task Create_Customer_ExistPhonenNumber_FaluerTest()
    {    
        // Given
        var command1 = new CreateCustomerCommand(
            "Aboyd",
            "Mhmd",
            "07731799009",
            "Ali@gmail.com",
            new List<CreateVehicleCommand>()
            {
                new ("Toyota", "Camry", 2023, "2345-A"),
                new ("Nisaan", "Sunny", 2020, "9321-C")
            }
        );

        // When
        await using (var context = fixture.CreateContext())
        {
            var handler = new Handler(context);
            var result = await handler.Handle(command1, CancellationToken.None);

            Assert.True(result.IsFailure);
            Assert.Equal("Customer.PhoneNumber.Exist", ResultFactory.GetErrorCode(result.Errors));
        }
    }

    [Fact]
    public async Task Create_Customer_ExistEmail_FaluerTest()
    {    
        // Given
        var command = new CreateCustomerCommand(
            "Aboyd",
            "Mhmd",
            "0781999009",   
            "Ali@gmail.com",
            new List<CreateVehicleCommand>()
            {
                new ("Toyota", "Camry", 2023, "52345-A"),
                new ("Nisaan", "Sunny", 2020, "99321-C")
            }
        );

        // When
        await using (var context = fixture.CreateContext())
        {
            var handler = new Handler(context);
            var result = await handler.Handle(command, CancellationToken.None);

            Assert.True(result.IsFailure);
            Assert.Equal("Customer.Email.Exist", ResultFactory.GetErrorCode(result.Errors));
        }
    }

   
}

