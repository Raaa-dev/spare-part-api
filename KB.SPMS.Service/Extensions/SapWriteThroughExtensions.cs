using KB.SPMS.Service.MaterialRequisitions.Post;
using KB.SPMS.Service.Sap;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace KB.SPMS.Service.Extensions;

public static class SapWriteThroughExtensions
{
    public static IServiceCollection AddSapWriteThrough(this IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetSection(SapWriteThroughOptions.SectionName);
        services.Configure<SapWriteThroughOptions>(section);

        services
            .AddHttpClient<ISapMaterialRequisitionClient, SapMaterialRequisitionClient>(ConfigureClient)
            .ConfigurePrimaryHttpMessageHandler(ConfigureHandler);

        services
            .AddHttpClient<ISapGoodsReceiptClient, SapGoodsReceiptClient>(ConfigureClient)
            .ConfigurePrimaryHttpMessageHandler(ConfigureHandler);

        services
            .AddHttpClient<ISapTransferClient, SapTransferClient>(ConfigureClient)
            .ConfigurePrimaryHttpMessageHandler(ConfigureHandler);

        services.AddScoped<IMaterialRequisitionWriteRepository, MaterialRequisitionWriteRepository>();

        return services;

        static void ConfigureClient(IServiceProvider serviceProvider, HttpClient client)
        {
            var options = serviceProvider.GetRequiredService<IOptions<SapWriteThroughOptions>>().Value;
            if (!string.IsNullOrWhiteSpace(options.BaseUrl))
            {
                client.BaseAddress = new Uri(options.BaseUrl);
            }

            var timeoutSeconds = Math.Clamp(options.TimeoutSeconds, 5, 120);
            client.Timeout = TimeSpan.FromSeconds(timeoutSeconds);
        }

        static HttpMessageHandler ConfigureHandler(IServiceProvider serviceProvider)
        {
            var options = serviceProvider.GetRequiredService<IOptions<SapWriteThroughOptions>>().Value;
            var handler = new HttpClientHandler();

            if (options.AllowInvalidHttpsCertificate)
            {
                handler.ServerCertificateCustomValidationCallback =
                    HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
            }

            return handler;
        }
    }
}
