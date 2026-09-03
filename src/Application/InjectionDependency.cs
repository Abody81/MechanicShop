using MechanicShop.Application.Common.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace MechanicShop.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediator(op =>
        {
            op.ServiceLifetime = ServiceLifetime.Singleton;
        });


        return services;
    }
}