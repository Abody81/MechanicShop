using MechanicShop.Domain.Entities.Vehicles;
using MechanicShop.Domain.Entities.Vehicles.ValueObjects;

namespace MechanicShop.Domain.UnitTests.Entities.Vehicles;

public class VehicleTest
{
    [Fact]
    public void Create_Vehicle_SucessTest()
    {
        var VehicleSpecificationResult = VehicleSpecification.Create("Marsids", "G class", 2020);
        
        var LicensePlateResult = LicensePlate.Create("ABC1234");

        var result = Vehicle.Create(VehicleSpecificationResult.Value, LicensePlateResult.Value);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(result.Value.VehicleSpecification, VehicleSpecificationResult.Value);
        Assert.Equal(result.Value.LicensePlate, LicensePlateResult.Value);
    }
    
}
