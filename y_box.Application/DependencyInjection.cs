using System.Reflection;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using y_box.Application.Common.Behaviors;

namespace y_box.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // 1. Validation Discovery: Automatically finds and registers all FluentValidation classes in this assembly
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        // 2. Mediator Setup: Configures MediatR to handle commands and queries
        services.AddMediatR(cfg => {
            // Scans assembly to map Commands/Queries to their respective Handlers
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            
            // 3. Pipeline Middleware: Injects a global validation step that executes before any handler logic
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        });

        return services;
    }
}