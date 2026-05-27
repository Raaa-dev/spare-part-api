using Asp.Versioning;
using KB.SPMS.API.Controllers;
using KB.SPMS.Service.SystemHealth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KB.SPMS.API.Controllers.v1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/system")]
[ApiExplorerSettings(GroupName = "v1")]
[Tags("System")]
public class SystemController : BaseController
{
    [HttpGet("health")]
    [AllowAnonymous]
    public async Task<ActionResult<SystemHealthResponse>> GetHealthAsync()
    {
        var result = await RunAsync<SystemHealthResponse, SystemHealthRequest>(new SystemHealthRequest());
        return Ok(result);
    }
}
