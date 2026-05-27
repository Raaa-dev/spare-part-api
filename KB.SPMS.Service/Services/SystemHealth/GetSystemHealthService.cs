using KB.SPMS.Service.SystemHealth;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace KB.SPMS.Service.SystemHealth;

public class GetSystemHealthService : BaseCommandService<SystemHealthResponse, SystemHealthRequest>
{
    private readonly IConfiguration _configuration;
    private readonly IHostEnvironment _hostEnvironment;

    public GetSystemHealthService(
        IConfiguration configuration,
        IHostEnvironment hostEnvironment,
        IServiceProvider serviceProvider)
        : base(serviceProvider)
    {
        _configuration = configuration;
        _hostEnvironment = hostEnvironment;
    }

    protected override Task<SystemHealthResponse> ExecuteAsync(SystemHealthRequest request)
    {
        var serviceName = _configuration["App:Name"] ?? "KB.SPMS.API";

        var response = new SystemHealthResponse
        {
            Data = new SystemHealthResponseData
            {
                ServiceName = serviceName,
                Environment = _hostEnvironment.EnvironmentName,
                ServerTime = DateTimeOffset.UtcNow
            }
        };

        return Task.FromResult(response);
    }
}
