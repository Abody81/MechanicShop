using MechanicShop.Domain.ValueObjects.PersonName;

namespace MechanicShop.Domain.UnitTests.ValueObjects;

public class PersonNameTest
{
    [Theory]
    [InlineData("Al-Jbory", "Ali's")]
    [InlineData("John", "Doe")]
    public void CreatePersonNameSuccessfullyTest(string firstName, string lastName)
    {
        // Act

        var result = PersonName.Create(firstName, lastName);

        // Assert

        Assert.True(result.IsSuccess);

        Assert.Equal(firstName, result.Value.FirstName);
        Assert.Equal(lastName, result.Value.LastName);

    }

    [Theory]
    [InlineData("", "Hassan")]
    [InlineData("Ali", "")]
    [InlineData("  ", "   ")]
    [InlineData("123", "aaa")]
    [InlineData("aaa", "123")]
    [InlineData("'-", "aaa")]
    [InlineData("aaa", "-'")]
    public void CreatePersonNameFailureTest(string firstName, string lastName)
    {
        // Act
        var result = PersonName.Create(firstName, lastName);

        // Assert
        Assert.True(result.IsFailure);
    }
    
}
