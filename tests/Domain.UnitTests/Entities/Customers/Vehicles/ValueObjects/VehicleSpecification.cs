using MechanicShop.Domain.Entities.Customers.Vehicles.ValueObjects;

namespace MechanicShop.Domain.UnitTests.Entities.Vehicles.ValueObjects;

public class VehicleSpecificationTests
{
    [Fact]
    public void Create_ValidSpecification_SuccessfullyTest()
    {
        // Arrange
        string Make = "B-W-M";
        string Model = "M5-Sport";
        short Year = Convert.ToInt16(DateTime.Now.Year + 1);

        // Act
        var result = VehicleSpecification.Create(Make, Model, Year);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(Make, result.Value.Make);
        Assert.Equal(Model, result.Value.Model);
        Assert.Equal(Year, result.Value.Year);
    }

    [Theory]
    [InlineData("","M5",2026)]
    [InlineData("-","M5",2026)]
    [InlineData(".","M5",2026)]
    [InlineData("@#$","M5",2026)]
    [InlineData("BMW","M5",2028)]
    public void Create_ValidSpecification_FailureTest(string make, string model, short year)
    {
        var result = VehicleSpecification.Create(make, model, year);

        // Assert
        Assert.True(result.IsFailure);
    }
}
