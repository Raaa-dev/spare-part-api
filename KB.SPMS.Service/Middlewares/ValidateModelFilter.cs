using System.Linq;
using System.Net;
using KB.SPMS.Service.Enums;
using Microsoft.AspNetCore.Mvc.Filters;

namespace KB.SPMS.Service.Middlewares;

public class ValidateModelFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (context.ActionDescriptor.EndpointMetadata.Any(m => m is SkipValidationAttribute))
        {
            return;
        }

        if (!context.ModelState.IsValid)
        {
            var errors = context.ModelState
                .Where(e => e.Value?.Errors.Count > 0)
                .ToDictionary(
                    entry => entry.Key,
                    entry => entry.Value?.Errors.Select(error => error.ErrorMessage).ToArray() ?? []);

            throw new ApiException(
                ErrorCodes.ValidationError,
                HttpStatusCode.BadRequest,
                errors);
        }
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
    }
}
