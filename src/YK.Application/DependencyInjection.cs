using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using YK.Application.Common.Behaviors;

namespace YK.Application;

/// <summary>
/// Registers all Application layer services: MediatR handlers, FluentValidation validators,
/// and MediatR pipeline behaviors (in execution order).
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        // MediatR: discover all handlers in this assembly
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);

            // Pipeline behaviors execute in the order registered (outer → inner)
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ExceptionHandlingBehavior<,>));
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(UnitOfWorkBehavior<,>));
        });

        // FluentValidation: discover all validators in this assembly
        services.AddValidatorsFromAssembly(assembly);

        return services;
    }
}
