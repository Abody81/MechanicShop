using MechanicShop.Infrastructure.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace MechanicShop.Application.UnitTests;

public class TestDatabaseFixtureSQLite : IAsyncLifetime
{
    private SqliteConnection _connection = null!;
    public DbContextOptions<AppDbContext> Options { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        // 1. فتح اتصال SQLite في الذاكرة وإبقاؤه مفتوحاً
        _connection = new SqliteConnection("Data Source=:memory:");
        await _connection.OpenAsync();

        // 2. إعداد الخيارات لاستخدام SQLite
        Options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        // 3. بناء الجداول والـ Schema
        await using var context = CreateContext();
        await context.Database.EnsureCreatedAsync();
    }

    /// <summary>
    /// ينشئ جلسة DbContext جديدة مرتبطة بنفس قاعدة البيانات في الذاكرة
    /// </summary>
    public AppDbContext CreateContext()
    {
        return new AppDbContext(Options);
    }

    public async Task DisposeAsync()
    {
        if (_connection != null)
        {
            await _connection.DisposeAsync();
        }
    }
}