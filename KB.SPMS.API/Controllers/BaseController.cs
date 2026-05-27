using KB.SPMS.Service.Contracts;
using KB.SPMS.Service.Commons;
using Microsoft.AspNetCore.Mvc;

namespace KB.SPMS.API.Controllers;

public abstract class BaseController : ControllerBase
{
    protected async Task<TResponse> RunAsync<TResponse, TRequest>(TRequest request)
    {
        var service = HttpContext.RequestServices
            .GetRequiredService<IBaseCommandService<TResponse, TRequest>>();

        return await service.RunAsync(request);
    }

    protected ActionResult<BaseResponse> NotImplementedEndpoint(string operationId)
    {
        return StatusCode(StatusCodes.Status501NotImplemented, new BaseResponse
        {
            Success = false,
            Message = $"Endpoint '{operationId}' is scaffolded but not implemented yet."
        });
    }
}
