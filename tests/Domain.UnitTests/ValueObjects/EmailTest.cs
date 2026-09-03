using System.Runtime.InteropServices;
using MechanicShop.Domain.ValueObjects.Email;

namespace MechanicShop.Domain.UnitTests.ValueObjects;

public class EmailTest
{
    [Theory]
    [InlineData("Abody@example.com")]
    [InlineData("example@Localhost")]
    public void Create_Email_SuccessTest(string email)
    {
        var result = Email.Create(email);
        // Then
        Assert.True(result.IsSuccess);
        Assert.Equal(email, result.Value?.Value);   
    }

    [Theory]
    [InlineData("example.com")]
    [InlineData("$@example.com")]
    public void Create_Email_FailureTest(string email)
    {
        var result = Email.Create(email);
        // Then
        Assert.True(result.IsFailure);
    }

}
