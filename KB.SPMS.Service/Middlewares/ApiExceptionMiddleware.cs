using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using KB.SPMS.Service.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace KB.SPMS.Service.Middlewares;

public class ApiExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ApiExceptionMiddleware> _logger;

    public ApiExceptionMiddleware(RequestDelegate next, ILogger<ApiExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var statusCode = (int)HttpStatusCode.InternalServerError;
        var message = "An unexpected error occurred.";
        string? code = null;
        IDictionary<string, string[]>? errors = null;

        if (exception is ApiException apiException)
        {
            statusCode = (int)apiException.StatusCode;
            message = apiException.Message;
            code = apiException.ErrorCode;
            errors = apiException.Errors;
        }
        else
        {
            _logger.LogError(exception, "Unhandled exception: {Message}", exception.Message);
        }

        var response = new ApiErrorResponse
        {
            Success = false,
            Message = message,
            Code = code,
            Errors = errors
        };

        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var payload = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(payload);
    }
}

public class ApiErrorResponse
{
    public bool Success { get; set; } = false;

    public string? Message { get; set; }

    public string? Code { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IDictionary<string, string[]>? Errors { get; set; }
}

public class ApiException : Exception
{
    public HttpStatusCode StatusCode { get; }

    public string? ErrorCode { get; }

    public IDictionary<string, string[]>? Errors { get; }

    public ApiException(
        ErrorCodes code,
        HttpStatusCode statusCode = HttpStatusCode.BadRequest,
        IDictionary<string, string[]>? errors = null)
        : base(code.GetMessage())
    {
        StatusCode = statusCode;
        ErrorCode = code.ToCodeString();
        Errors = errors;
    }

    public ApiException(
        string message,
        ErrorCodes code,
        HttpStatusCode statusCode = HttpStatusCode.BadRequest,
        IDictionary<string, string[]>? errors = null)
        : base(message)
    {
        StatusCode = statusCode;
        ErrorCode = code.ToCodeString();
        Errors = errors;
    }
}
