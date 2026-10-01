using System.Reflection;

namespace MechanicShop.Application.UnitTests;

public class TestHygieneTests
{
    [Fact]
    public void Only_One_Test_Should_Have_LogSql_Attribute()
    {
        var tagged = typeof(TestHygieneTests).Assembly
            .GetTypes()
            .SelectMany(t => t.GetMethods(
                BindingFlags.Public | 
                BindingFlags.NonPublic | 
                BindingFlags.Instance | 
                BindingFlags.Static))
            .Where(m => m.GetCustomAttribute<LogSqlAttribute>() != null)
            .Select(m => $"{m.DeclaringType?.Name}.{m.Name}")
            .ToList();

        Assert.True(tagged.Count <= 1,
            $"[LogSql Error]: نسيت الـ Attribute مضافاً على أكثر من دالة: {string.Join(", ", tagged)}");
    }
}
