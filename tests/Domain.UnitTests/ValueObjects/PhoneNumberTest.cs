using MechanicShop.Domain.ValueObjects.PhoneNumber;

namespace MechanicShop.Domain.UnitTests.ValueObjects;

public class PhoneNumberTest
{

    [Theory]
    [InlineData("07819087599")]
    [InlineData("+1(555)019-2834")]
    public void CreatePhoneNumber_SuccessfullyTest(string phoneNumber)
    {
        // Act

        var result = PhoneNumber.Create(phoneNumber);

        // Assert

        Assert.True(result.IsSuccess);
        Assert.Equal(phoneNumber, result.Value.Value);
    }


    [Theory]
    [InlineData("1234567")]
    [InlineData("-07819087599")]
    public void CreatePhoneNumber_FailureTest(string phoneNumber)
    {
        // Act

        var result = PhoneNumber.Create(phoneNumber);

        // Assert

        Assert.True(result.IsFailure);
    }
}
