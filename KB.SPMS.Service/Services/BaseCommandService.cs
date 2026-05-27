using System.Diagnostics;
using KB.SPMS.Service.Contracts;
using KB.SPMS.Service.Middlewares;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace KB.SPMS.Service;

public abstract class BaseCommandService<TResponse, TRequest> : IBaseCommandService<TResponse, TRequest>
{
    protected readonly IServiceProvider ServiceProvider;
    private readonly ILogger _logger;

    protected BaseCommandService(IServiceProvider serviceProvider)
    {
        ServiceProvider = serviceProvider;

        var loggerFactory = serviceProvider.GetService(typeof(ILoggerFactory)) as ILoggerFactory;
        _logger = loggerFactory?.CreateLogger(GetType()) ?? NullLogger.Instance;
    }

    protected ILogger Logger => _logger;

    public async Task<TResponse> RunAsync(TRequest request)
    {
        var operation = GetType().Name;
        var stopwatch = Stopwatch.StartNew();

        _logger.LogInformation("{Operation} started.", operation);

        try
        {
            var response = await ExecuteAsync(request);

            stopwatch.Stop();
            _logger.LogInformation(
                "{Operation} completed in {ElapsedMs}ms.",
                operation,
                stopwatch.ElapsedMilliseconds);

            return response;
        }
        catch (ApiException ex)
        {
            stopwatch.Stop();

            _logger.LogWarning(
                ex,
                "{Operation} failed in {ElapsedMs}ms. Code={ErrorCode} Status={StatusCode}",
                operation,
                stopwatch.ElapsedMilliseconds,
                ex.ErrorCode,
                (int)ex.StatusCode);

            throw;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "{Operation} failed in {ElapsedMs}ms.", operation, stopwatch.ElapsedMilliseconds);
            throw;
        }
    }

    protected abstract Task<TResponse> ExecuteAsync(TRequest request);
}
