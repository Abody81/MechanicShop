using System.Reflection;
using Xunit.Sdk;

namespace MechanicShop.Application.UnitTests;

public static class SqlLoggingContext
{
    private static readonly AsyncLocal<bool> _isLoggingEnabled = new();
    
    private static readonly object _fileLock = new();
    public static string FilePath => Path.Combine(AppContext.BaseDirectory, "../../../" , "QueriesLog.txt");

    public static bool IsLoggingEnabled
    {
        get => _isLoggingEnabled.Value;
        set => _isLoggingEnabled.Value = value;
    }

    public static void WriteToFile(string message)
    {
        lock (_fileLock)
        {
            File.AppendAllText(FilePath, message + Environment.NewLine + new string('-', 50) + Environment.NewLine);
        }
    }

    public static void ResetFile()
    {
        lock (_fileLock)
        {
            if (File.Exists(FilePath))
            {
                File.Delete(FilePath);
            }
        }
    }
}

[AttributeUsage(AttributeTargets.Method)]
public class LogSqlAttribute : BeforeAfterTestAttribute
{
    public override void Before(MethodInfo methodUnderTest)
    {
        SqlLoggingContext.ResetFile();
        SqlLoggingContext.IsLoggingEnabled = true;
    }

    public override void After(MethodInfo methodUnderTest)
    {
        SqlLoggingContext.IsLoggingEnabled = false;
    }
}