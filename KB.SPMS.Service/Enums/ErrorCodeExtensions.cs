namespace KB.SPMS.Service.Enums;

public static class ErrorCodeExtensions
{
    public static string ToCodeString(this ErrorCodes code)
    {
        return code switch
        {
            ErrorCodes.InternalError => "INTERNAL_ERROR",
            ErrorCodes.BadRequest => "BAD_REQUEST",
            ErrorCodes.ValidationError => "VALIDATION_ERROR",
            ErrorCodes.Unauthorized => "UNAUTHORIZED",
            ErrorCodes.Forbidden => "FORBIDDEN",
            ErrorCodes.NotFound => "NOT_FOUND",
            ErrorCodes.Conflict => "CONFLICT",
            ErrorCodes.TooManyRequests => "TOO_MANY_REQUESTS",
            _ => "INTERNAL_ERROR"
        };
    }

    public static string GetMessage(this ErrorCodes code)
    {
        return code switch
        {
            ErrorCodes.BadRequest => "Bad request.",
            ErrorCodes.ValidationError => "Validation failed.",
            ErrorCodes.Unauthorized => "Unauthorized.",
            ErrorCodes.Forbidden => "Forbidden.",
            ErrorCodes.NotFound => "Resource not found.",
            ErrorCodes.Conflict => "Conflict.",
            ErrorCodes.TooManyRequests => "Too many requests.",
            _ => "An unexpected error occurred."
        };
    }
}
