using MechanicShop.Domain.Entities.Customers;
using MechanicShop.Domain.Entities.Customers.Vehicles;
using MechanicShop.Domain.Entities.Customers.Vehicles.ValueObjects;
using MechanicShop.Domain.ValueObjects.Email;
using MechanicShop.Domain.ValueObjects.PersonName;
using MechanicShop.Domain.ValueObjects.PhoneNumber;

namespace MechanicShop.Domain.UnitTests.Entities.Customers;

public class CustomerTest
{
    [Fact]
    public void Create_Customer_SuccessTest()
    {
        // Given
        var nameResult = PersonName.Create("John", "Doe");
        var phoneResult = PhoneNumber.Create("1234567890");
        var emailResult = Email.Create("john.doe@example.com");

        // create a list of vehicles

        var vehicleSpecResult1 = VehicleSpecification.Create("Toyota", "Camry", 2020);
        var licensePlateResult1 = LicensePlate.Create("ABC1234");

        var vehicleSpecResult2 = VehicleSpecification.Create("Honda", "Civic", 2019);
        var licensePlateResult2 = LicensePlate.Create("XYZ5678");

        var vehiclesData = new List<InitialVehicleData>
        {
            new (vehicleSpecResult1.Value, licensePlateResult1.Value),
            new (vehicleSpecResult2.Value, licensePlateResult2.Value),
        };

        // When
        var result = Customer.Create(nameResult.Value, phoneResult.Value, emailResult.Value, vehiclesData);

        // Then
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(nameResult.Value, result.Value.Name);
        Assert.Equal(phoneResult.Value, result.Value.Phone);
        Assert.Equal(emailResult.Value, result.Value.Email);
        Assert.Equal(vehiclesData.Count, result.Value.Vehicles.Count);
    }

    [Fact]
    public void Create_Customer_FaluierTest()
    {
        // Given
        var nameResult = PersonName.Create("John", "Doe");
        var phoneResult = PhoneNumber.Create("1234567890");
        var emailResult = Email.Create("john.doe@example.com");
        // When
    
        // Then
    }
}
