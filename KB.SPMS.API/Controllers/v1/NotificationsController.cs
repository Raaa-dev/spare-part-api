using Asp.Versioning;
using KB.SPMS.API.Controllers;
using KB.SPMS.Service.Commons;
using KB.SPMS.Service.Notifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KB.SPMS.API.Controllers.v1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}")]
[ApiExplorerSettings(GroupName = "v1")]
[Tags("Notifications")]
public class NotificationsController : BaseController
{
    [HttpGet("notifications")]
    [Authorize(Roles = "Administrator,Spare Parts Team,Engineer,Engineer Supervisor")]
    public async Task<ActionResult<BaseResponse>> Listnotifications([FromQuery] int? page = null, [FromQuery] int? pagesize = null)
    {
        var result = await RunAsync<ActionResult, ListNotificationsRequest>(new ListNotificationsRequest
        {
            Page = page,
            PageSize = pagesize
        });

        return result;
    }

    [HttpPost("notifications/read-all")]
    [Authorize(Roles = "Administrator,Spare Parts Team,Engineer,Engineer Supervisor")]
    public async Task<ActionResult<BaseResponse>> Markallnotificationsread()
    {
        var result = await RunAsync<ActionResult, MarkAllNotificationsReadRequest>(new MarkAllNotificationsReadRequest());
        return result;
    }

    [HttpPatch("notifications/{notificationId}/read")]
    [Authorize(Roles = "Administrator,Spare Parts Team,Engineer,Engineer Supervisor")]
    public async Task<ActionResult<BaseResponse>> Marknotificationread([FromRoute] long notificationid)
    {
        var result = await RunAsync<ActionResult, MarkNotificationReadRequest>(new MarkNotificationReadRequest
        {
            NotificationId = notificationid
        });

        return result;
    }
}
