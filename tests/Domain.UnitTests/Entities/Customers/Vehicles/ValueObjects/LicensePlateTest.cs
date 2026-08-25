using MechanicShop.Domain.Entities.Customers.Vehicles.ValueObjects;

namespace MechanicShop.Domain.UnitTests.Entities.Vehicles.ValueObjects;

public class LicensePlateTest
{
    [Theory]
    [InlineData("AB1234")]
    [InlineData("A-1")]
    public void Create_LicensePlate_SuccessfullyTest(string licensePlate)
    {
        // Act
        var result = LicensePlate.Create(licensePlate);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(licensePlate, result.Value.Value);
    }

    [Theory]
    [InlineData("A123456789")]
    [InlineData(".")]
    [InlineData("-")]
    [InlineData("-ABC-123")]
    public void Create_LicensePlate_FailureTest(string licensePlate)
    {
        var result = LicensePlate.Create(licensePlate);

        // Assert
        Assert.True(result.IsFailure);
    }
}
