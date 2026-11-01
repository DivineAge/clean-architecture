using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Test.Common.Application;

public static class ApplicationConfiguration
{
    public static IServiceCollection AddApplication(this IServiceCollection services, Assembly[] assemblies)
    {
        services.AddMediatR(config =>
        {
            config.RegisterServicesFromAssemblies(assemblies);
            config.AddBehavior(typeof(ValidationPipelineBehavior<,>));


        });
        services.AddValidatorsFromAssemblies(assemblies, includeInternalTypes: true);
        return services;
    }

}
