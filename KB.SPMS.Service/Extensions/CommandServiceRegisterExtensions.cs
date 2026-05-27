using System.Reflection;
using KB.SPMS.Service.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace KB.SPMS.Service.Extensions;

public static class CommandServiceRegisterExtensions
{
    public static IServiceCollection AddCommandServices(this IServiceCollection services, Assembly assembly)
    {
        var baseInterface = typeof(IBaseCommandService<,>);

        var implementations = assembly
            .GetTypes()
            .Where(type => type is { IsAbstract: false, IsInterface: false })
            .Select(type => new
            {
                Implementation = type,
                Interfaces = type
                    .GetInterfaces()
                    .Where(serviceInterface =>
                        serviceInterface.IsGenericType &&
                        serviceInterface.GetGenericTypeDefinition() == baseInterface)
            });

        foreach (var implementation in implementations)
        {
            foreach (var serviceInterface in implementation.Interfaces)
            {
                services.AddScoped(serviceInterface, implementation.Implementation);
            }
        }

        return services;
    }
}
