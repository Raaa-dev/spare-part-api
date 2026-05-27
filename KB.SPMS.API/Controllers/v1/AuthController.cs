using Asp.Versioning;
using KB.SPMS.API.Controllers;
using KB.SPMS.Service.Auth;
using KB.SPMS.Service.Commons;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KB.SPMS.API.Controllers.v1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}")]
[ApiExplorerSettings(GroupName = "v1")]
[Tags("Auth")]
public class AuthController : BaseController
{
    [HttpGet("auth/me")]
    [Authorize(Roles = "Administrator,Spare Parts Team,Engineer,Engineer Supervisor")]
    public async Task<ActionResult<BaseResponse>> Getauthme()
    {
        var result = await RunAsync<ActionResult, GetAuthMeRequest>(new GetAuthMeRequest());
        return result;
    }

    [HttpGet("auth/permissions")]
    [Authorize(Roles = "Administrator,Spare Parts Team,Engineer,Engineer Supervisor")]
    public async Task<ActionResult<BaseResponse>> Getmypermissions()
    {
        var result = await RunAsync<ActionResult, GetMyPermissionsRequest>(new GetMyPermissionsRequest());
        return result;
    }

    [HttpGet("auth/roles")]
    [Authorize(Roles = "Administrator,Spare Parts Team,Engineer,Engineer Supervisor")]
    public async Task<ActionResult<BaseResponse>> Getmyroles()
    {
        var result = await RunAsync<ActionResult, GetMyRolesRequest>(new GetMyRolesRequest());
        return result;
    }
}
