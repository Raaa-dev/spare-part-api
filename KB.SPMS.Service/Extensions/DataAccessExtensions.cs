using KB.SPMS.Service.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace KB.SPMS.Service.Extensions;

public static class DataAccessExtensions
{
    public static IServiceCollection AddSpmsDataAccess(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<SpmsDbContext>((_, options) =>
        {
            var connectionString = configuration.GetConnectionString("Postgres");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "PostgreSQL connection is not configured. Missing ConnectionStrings:Postgres.");
            }

            options.UseNpgsql(connectionString, npgsqlOptions =>
            {
                npgsqlOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(5), null);
            });
        });

        return services;
    }
}
