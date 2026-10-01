using MechanicShop.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Testcontainers.PostgreSql;
using Npgsql;
using Respawn;
using Mediator;
using MechanicShop.Api;
using MechanicShop.Infrastructure;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace MechanicShop.Application.UnitTests;

public class DockerWebAppFactory : WebApplicationFactory<IAssemblyMarker>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _dbContainer = new PostgreSqlBuilder("postgres:16-alpine")
        .WithDatabase("test_db") // Static name required for WithReuse(true) to work!
        .WithUsername("postgres")
        .WithPassword("test")
        .WithReuse(true)
        .Build();

    private Respawner _respawner = null!;
    private NpgsqlConnection _connection = null!;

    public async Task InitializeAsync()
    {
        await _dbContainer.StartAsync();

        string connectionString = _dbContainer.GetConnectionString();

        // Apply EF Core migrations
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>()
            .ConfigureAppDbContext(connectionString);

        await using var dbContext = new AppDbContext(optionsBuilder.Options);
        await dbContext.Database.MigrateAsync();

        string fullPath = Path.Combine(AppContext.BaseDirectory, "../../../", "connection.txt");
        await File.WriteAllTextAsync(fullPath, connectionString);

        // Initialize Respawn connection
        _connection = new NpgsqlConnection(connectionString);
        await _connection.OpenAsync();

        _respawner = await Respawner.CreateAsync(_connection, new RespawnerOptions
        {
            DbAdapter = DbAdapter.Postgres,
            SchemasToInclude = new[] { "public" },
            TablesToIgnore = new Respawn.Graph.Table[]
            {
                "__EFMigrationsHistory" // Prevents Respawn from wiping migration tracking
            }
        });
    }

    public async Task ResetDatabaseAsync()
    {
        await _respawner.ResetAsync(_connection);
    }

    public Action<string>? Output { get; set; }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IHostedService>();

            services.RemoveAll<DbContextOptions<AppDbContext>>();

            services.AddDbContext<AppDbContext>(options =>
            {
                options.ConfigureAppDbContext(_dbContainer.GetConnectionString())
                 .LogTo(
                           message =>
                           {
                               if (SqlLoggingContext.IsLoggingEnabled)
                               {
                                   Console.WriteLine(message);
                                   SqlLoggingContext.WriteToFile(message);
                               }
                           },
                           new[] { DbLoggerCategory.Database.Command.Name },
                           LogLevel.Information
                       )
                    .EnableSensitiveDataLogging()
                    .EnableDetailedErrors();
            });
        });
    }

    // protected override void ConfigureWebHost(IWebHostBuilder builder)
    // {
    //     builder.UseEnvironment("Testing");

    //     builder.ConfigureServices(services =>
    //     {
    //         // 1. Swap real DB with Testcontainers DB
    //         services.RemoveAll<DbContextOptions<AppDbContext>>();
    //         services.AddDbContext<AppDbContext>(options =>
    //         {
    //             options.UseNpgsql(_dbContainer.GetConnectionString());
    //         });

    //         // 2. Disable background workers
    //         services.RemoveAll<IHostedService>();

    //         // 3. Replace external email service with a mock/fake
    //         services.RemoveAll<IEmailSender>();
    //         services.AddScoped<IEmailSender, FakeEmailSender>();
    //     });


    public new async Task DisposeAsync()
    {
        if (_connection != null)
        {
            await _connection.DisposeAsync();
        }

        await _dbContainer.DisposeAsync();
        await base.DisposeAsync();
    }

    public TestScope CreateSubcutaneousScope()
    {
        var scope = Services.CreateScope();

        return new TestScope(scope);
    }

}

public class TestScope : IDisposable
{
    private readonly IServiceScope _scope;

    public IMediator Mediator { get; }
    public AppDbContext DbContext { get; }

    public TestScope(IServiceScope scope)
    {
        _scope = scope;
        Mediator = _scope.ServiceProvider.GetRequiredService<IMediator>();
        DbContext = _scope.ServiceProvider.GetRequiredService<AppDbContext>();
    }

    public void Dispose()
    {
        _scope.Dispose();
        GC.SuppressFinalize(this);
    }
}
