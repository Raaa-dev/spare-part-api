using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace KB.SPMS.Service.Sap;

public class SapTransferClient : ISapTransferClient
{
    private readonly HttpClient _httpClient;
    private readonly SapWriteThroughOptions _options;
    private readonly ILogger<SapTransferClient> _logger;

    public SapTransferClient(
        HttpClient httpClient,
        IOptions<SapWriteThroughOptions> options,
        ILogger<SapTransferClient> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<SapTransferPostResult> PostTransferAsync(
        SapTransferPostRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_options.BaseUrl))
        {
            if (_options.UseMockWhenUnconfigured)
            {
                return new SapTransferPostResult
                {
                    Outcome = SapCallOutcome.Success,
                    SapTransferNo = $"MOCK-TR-{DateTimeOffset.UtcNow:yyyyMMddHHmmss}",
                    Message = "Mock SAP response (SapWriteThrough:UseMockWhenUnconfigured=true).",
                    RawResponse = "{\"source\":\"mock\"}"
                };
            }

            return new SapTransferPostResult
            {
                Outcome = SapCallOutcome.BusinessError,
                Message = "SAP endpoint is not configured."
            };
        }

        var path = string.IsNullOrWhiteSpace(_options.TransferPostPath)
            ? "/transfers/post"
            : _options.TransferPostPath;

        using var message = new HttpRequestMessage(HttpMethod.Post, path);

        if (!string.IsNullOrWhiteSpace(_options.ApiKeyHeaderName) &&
            !string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            message.Headers.TryAddWithoutValidation(_options.ApiKeyHeaderName, _options.ApiKey);
        }

        message.Headers.TryAddWithoutValidation("X-Correlation-Id", request.CorrelationId);
        message.Headers.TryAddWithoutValidation("X-Idempotency-Key", request.IdempotencyKey);

        var payload = new
        {
            correlationId = request.CorrelationId,
            idempotencyKey = request.IdempotencyKey,
            transferNo = request.TransferNo,
            originType = request.OriginType,
            sourceStorageCode = request.SourceStorageCode,
            targetStorageCode = request.TargetStorageCode,
            remarks = request.Remarks,
            postedBy = request.PostedBy,
            postedAtUtc = DateTimeOffset.UtcNow,
            items = request.Items.Select(item => new
            {
                lineNo = item.LineNo,
                materialCode = item.MaterialCode,
                transferQty = item.TransferQty,
                sourceBinCode = item.SourceBinCode,
                targetBinCode = item.TargetBinCode
            })
        };

        message.Content = JsonContent.Create(payload);

        try
        {
            using var response = await _httpClient.SendAsync(message, cancellationToken);
            var rawResponse = await response.Content.ReadAsStringAsync(cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                var (sapTransferNo, success, responseMessage) = ParseSapResponse(rawResponse);

                if (success == false)
                {
                    return new SapTransferPostResult
                    {
                        Outcome = SapCallOutcome.BusinessError,
                        Message = responseMessage ?? "SAP returned unsuccessful response.",
                        RawResponse = rawResponse
                    };
                }

                return new SapTransferPostResult
                {
                    Outcome = SapCallOutcome.Success,
                    SapTransferNo = sapTransferNo,
                    Message = responseMessage ?? "SAP post successful.",
                    RawResponse = rawResponse
                };
            }

            if (response.StatusCode is HttpStatusCode.BadRequest
                or HttpStatusCode.Unauthorized
                or HttpStatusCode.Forbidden
                or HttpStatusCode.NotFound
                or HttpStatusCode.Conflict
                or HttpStatusCode.UnprocessableEntity)
            {
                var (_, _, responseMessage) = ParseSapResponse(rawResponse);
                return new SapTransferPostResult
                {
                    Outcome = SapCallOutcome.BusinessError,
                    Message = responseMessage ?? $"SAP rejected request with {(int)response.StatusCode}.",
                    RawResponse = rawResponse
                };
            }

            return new SapTransferPostResult
            {
                Outcome = SapCallOutcome.Unknown,
                Message = $"SAP responded with {(int)response.StatusCode}.",
                RawResponse = rawResponse
            };
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning(ex, "SAP request timed out for Transfer {TransferNo}.", request.TransferNo);
            return new SapTransferPostResult
            {
                Outcome = SapCallOutcome.Unknown,
                Message = "SAP request timed out."
            };
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "SAP request failed for Transfer {TransferNo}.", request.TransferNo);
            return new SapTransferPostResult
            {
                Outcome = SapCallOutcome.Unknown,
                Message = "Unable to connect to SAP."
            };
        }
    }

    private static (string? SapTransferNo, bool? Success, string? Message) ParseSapResponse(string rawResponse)
    {
        if (string.IsNullOrWhiteSpace(rawResponse))
        {
            return (null, null, null);
        }

        try
        {
            using var doc = JsonDocument.Parse(rawResponse);
            var root = doc.RootElement;

            var success = TryGetBoolean(root, "success");
            var sapTransferNo = TryGetString(root, "sapTransferNo", "transferNo", "documentNo");
            var message = TryGetString(root, "message", "errorMessage", "detail");

            return (sapTransferNo, success, message);
        }
        catch (JsonException)
        {
            return (null, null, null);
        }
    }

    private static string? TryGetString(JsonElement root, params string[] propertyNames)
    {
        foreach (var propertyName in propertyNames)
        {
            if (root.TryGetProperty(propertyName, out var value) && value.ValueKind == JsonValueKind.String)
            {
                return value.GetString();
            }
        }

        return null;
    }

    private static bool? TryGetBoolean(JsonElement root, params string[] propertyNames)
    {
        foreach (var propertyName in propertyNames)
        {
            if (root.TryGetProperty(propertyName, out var value))
            {
                if (value.ValueKind == JsonValueKind.True)
                {
                    return true;
                }

                if (value.ValueKind == JsonValueKind.False)
                {
                    return false;
                }
            }
        }

        return null;
    }
}
