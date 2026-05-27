using Asp.Versioning;
using KB.SPMS.API.Controllers;
using KB.SPMS.Service.Commons;
using KB.SPMS.Service.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KB.SPMS.API.Controllers.v1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}")]
[ApiExplorerSettings(GroupName = "v1")]
[Tags("Users")]
public class UsersController : BaseController
{
    [HttpGet("users")]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult<BaseResponse>> Listusers([FromQuery] int? page = null, [FromQuery] int? pagesize = null, [FromQuery] string? search = null)
    {
        var result = await RunAsync<ActionResult, ListUsersRequest>(new ListUsersRequest
        {
            Page = page,
            PageSize = pagesize,
            Search = search
        });

        return result;
    }

    [HttpPost("users")]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult<BaseResponse>> Createuser([FromBody] UserUpsertRequestBody body)
    {
        var result = await RunAsync<ActionResult, CreateUserRequest>(new CreateUserRequest
        {
            ExternalUserId = body.ExternalUserId,
            Username = body.Username,
            DisplayName = body.DisplayName,
            Email = body.Email,
            SupervisorUserId = body.SupervisorUserId,
            Roles = body.Roles
        });

        return result;
    }

    [HttpGet("users/{userId}")]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult<BaseResponse>> Getuserbyid([FromRoute] long userid)
    {
        var result = await RunAsync<ActionResult, GetUserByIdRequest>(new GetUserByIdRequest { UserId = userid });
        return result;
    }

    [HttpPut("users/{userId}")]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult<BaseResponse>> Updateuser([FromRoute] long userid, [FromBody] UserUpsertRequestBody body)
    {
        var result = await RunAsync<ActionResult, UpdateUserRequest>(new UpdateUserRequest
        {
            UserId = userid,
            ExternalUserId = body.ExternalUserId,
            Username = body.Username,
            DisplayName = body.DisplayName,
            Email = body.Email,
            SupervisorUserId = body.SupervisorUserId,
            Roles = body.Roles
        });

        return result;
    }

    [HttpPut("users/{userId}/roles")]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult<BaseResponse>> Assignuserroles([FromRoute] long userid, [FromBody] UserRolesRequestBody body)
    {
        var result = await RunAsync<ActionResult, AssignUserRolesRequest>(new AssignUserRolesRequest
        {
            UserId = userid,
            Roles = body.Roles
        });

        return result;
    }

    [HttpPatch("users/{userId}/status")]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult<BaseResponse>> Updateuserstatus([FromRoute] long userid, [FromBody] UserStatusRequestBody body)
    {
        var result = await RunAsync<ActionResult, UpdateUserStatusRequest>(new UpdateUserStatusRequest
        {
            UserId = userid,
            IsActive = body.IsActive
        });

        return result;
    }

    [HttpPut("users/{userId}/supervisor")]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult<BaseResponse>> Assignusersupervisor([FromRoute] long userid, [FromBody] UserSupervisorRequestBody body)
    {
        var result = await RunAsync<ActionResult, AssignUserSupervisorRequest>(new AssignUserSupervisorRequest
        {
            UserId = userid,
            SupervisorUserId = body.SupervisorUserId
        });

        return result;
    }
}
