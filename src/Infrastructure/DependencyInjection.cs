using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MechanicShop.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<AppDbContext>(options =>
            options.ConfigureAppDbContext(connectionString!));

        services.AddScoped<IAppDbContext, AppDbContext>();

        return services;
    }
}

public static class DbContextExtensions
{
    public static TBuilder ConfigureAppDbContext<TBuilder>(
        this TBuilder options, string connectionString) where TBuilder : DbContextOptionsBuilder
    {
        options
            .UseNpgsql(connectionString)
            .UseSnakeCaseNamingConvention();

        return options;
    }
}