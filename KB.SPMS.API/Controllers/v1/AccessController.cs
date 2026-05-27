using Asp.Versioning;
using KB.SPMS.API.Controllers;
using KB.SPMS.Service.Access;
using KB.SPMS.Service.Commons;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KB.SPMS.API.Controllers.v1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}")]
[ApiExplorerSettings(GroupName = "v1")]
[Tags("Access")]
public class AccessController : BaseController
{
    [HttpGet("permissions")]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult<BaseResponse>> Listpermissions()
    {
        var result = await RunAsync<ActionResult, ListPermissionsRequest>(new ListPermissionsRequest());
        return result;
    }

    [HttpGet("roles")]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult<BaseResponse>> Listroles()
    {
        var result = await RunAsync<ActionResult, ListRolesRequest>(new ListRolesRequest());
        return result;
    }
}
