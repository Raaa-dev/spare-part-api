using KB.SPMS.Service.Contracts;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace KB.SPMS.Service.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSpmsDataAccess(configuration);
        services.AddRolePolicies();
        services.AddSapWriteThrough(configuration);
        services.AddCommandServices(typeof(IBaseCommandService<,>).Assembly);
        return services;
    }
}
