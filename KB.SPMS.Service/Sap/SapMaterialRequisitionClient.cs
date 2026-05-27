using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace KB.SPMS.Service.Sap;

public class SapMaterialRequisitionClient : ISapMaterialRequisitionClient
{
    private readonly HttpClient _httpClient;
    private readonly SapWriteThroughOptions _options;
    private readonly ILogger<SapMaterialRequisitionClient> _logger;

    public SapMaterialRequisitionClient(
        HttpClient httpClient,
        IOptions<SapWriteThroughOptions> options,
        ILogger<SapMaterialRequisitionClient> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<SapMaterialRequisitionPostResult> PostMaterialRequisitionAsync(
        SapMaterialRequisitionPostRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_options.BaseUrl))
        {
            if (_options.UseMockWhenUnconfigured)
            {
                return new SapMaterialRequisitionPostResult
                {
                    Outcome = SapCallOutcome.Success,
                    SapGiNo = $"MOCK-GI-{DateTimeOffset.UtcNow:yyyyMMddHHmmss}",
                    Message = "Mock SAP response (SapWriteThrough:UseMockWhenUnconfigured=true).",
                    RawResponse = "{\"source\":\"mock\"}"
                };
            }

            return new SapMaterialRequisitionPostResult
            {
                Outcome = SapCallOutcome.BusinessError,
                Message = "SAP endpoint is not configured."
            };
        }

        var path = string.IsNullOrWhiteSpace(_options.MaterialRequisitionPostPath)
            ? "/material-requisitions/post"
            : _options.MaterialRequisitionPostPath;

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
            materialRequisitionNo = request.MrNo,
            remarks = request.Remarks,
            postedBy = request.PostedBy,
            postedAtUtc = DateTimeOffset.UtcNow
        };

        message.Content = JsonContent.Create(payload);

        try
        {
            using var response = await _httpClient.SendAsync(message, cancellationToken);
            var rawResponse = await response.Content.ReadAsStringAsync(cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                var (sapGiNo, success, responseMessage) = ParseSapResponse(rawResponse);

                if (success == false)
                {
                    return new SapMaterialRequisitionPostResult
                    {
                        Outcome = SapCallOutcome.BusinessError,
                        Message = responseMessage ?? "SAP returned unsuccessful response.",
                        RawResponse = rawResponse
                    };
                }

                return new SapMaterialRequisitionPostResult
                {
                    Outcome = SapCallOutcome.Success,
                    SapGiNo = sapGiNo,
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
                return new SapMaterialRequisitionPostResult
                {
                    Outcome = SapCallOutcome.BusinessError,
                    Message = responseMessage ?? $"SAP rejected request with {(int)response.StatusCode}.",
                    RawResponse = rawResponse
                };
            }

            return new SapMaterialRequisitionPostResult
            {
                Outcome = SapCallOutcome.Unknown,
                Message = $"SAP responded with {(int)response.StatusCode}.",
                RawResponse = rawResponse
            };
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning(ex, "SAP request timed out for MR {MrNo}.", request.MrNo);
            return new SapMaterialRequisitionPostResult
            {
                Outcome = SapCallOutcome.Unknown,
                Message = "SAP request timed out."
            };
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "SAP request failed for MR {MrNo}.", request.MrNo);
            return new SapMaterialRequisitionPostResult
            {
                Outcome = SapCallOutcome.Unknown,
                Message = "Unable to connect to SAP."
            };
        }
    }

    private static (string? SapGiNo, bool? Success, string? Message) ParseSapResponse(string rawResponse)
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
            var sapGiNo = TryGetString(root, "sapGiNo", "giNo", "goodsIssueNo", "documentNo");
            var message = TryGetString(root, "message", "errorMessage", "detail");

            return (sapGiNo, success, message);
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
