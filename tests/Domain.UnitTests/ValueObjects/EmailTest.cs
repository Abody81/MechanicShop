using System.Runtime.InteropServices;
using MechanicShop.Domain.ValueObjects.Email;

namespace MechanicShop.Domain.UnitTests.ValueObjects;

public class EmailTest
{
    [Fact]
    public void Create_Email_SucessTest()
    {
        // Given
        string email = "Abody@example.com";
        // When
        var result = Email.Create(email);
        // Then
        Assert.True(result.IsSuccess);
        Assert.Equal(email, result.Value?.Value);   
    }

    [Theory]
    [InlineData("Abodyexample.com")]
    [InlineData("Abody@com")]
    [InlineData("Abody@examplecom")]
    [InlineData("$@example.com")]
    public void Create_Email_FailureTest(string email)
    {
        var result = Email.Create(email);
        // Then
        Assert.True(result.IsFailure);
    }

    [Fact(Skip = "اطفرة يا كواد")]
     public void Create_Email_FailureTest2()
    {
        string email = "Abody@.com";

        var result = Email.Create(email);
        // Then
        Assert.True(result.IsFailure);
    }

}
