using MechanicShop.Application.Common.Interfaces;
using Mediator;
using Microsoft.Extensions.DependencyInjection;
using ServiceScan.SourceGenerator;

namespace MechanicShop.Application;

public static partial class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediator(op =>
        {
            op.ServiceLifetime = ServiceLifetime.Transient;
        });

     //   services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

      //  services.AddValidators();

        return services;
    }

    // [GenerateServiceRegistrations(
    // AssignableTo = typeof(IValidator<>),
    // Lifetime = ServiceLifetime.Transient)]
    // public static partial IServiceCollection AddValidators(this IServiceCollection services);
}