using MechanicShop.Domain.Entities.Customers.Vehicles;
using MechanicShop.Domain.Entities.Customers.Vehicles.ValueObjects;

namespace MechanicShop.Domain.UnitTests.Entities.Vehicles;

public class VehicleTest
{
    [Fact]
    public void Create_Vehicle_SucessTest()
    {
        var VehicleSpecificationResult = VehicleSpecification.Create("Marsids", "G class", 2020);
        
        var LicensePlateResult = LicensePlate.Create("ABC1234");

        var result = Vehicle.Create(Guid.CreateVersion7(), VehicleSpecificationResult.Value, LicensePlateResult.Value);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(result.Value.VehicleSpecification, VehicleSpecificationResult.Value);
        Assert.Equal(result.Value.LicensePlate, LicensePlateResult.Value);
        
        if (result.Value?.CustomerId == null || result.Value.CustomerId == Guid.Empty)
            Assert.Fail("Guid empty");
    }
    
}
