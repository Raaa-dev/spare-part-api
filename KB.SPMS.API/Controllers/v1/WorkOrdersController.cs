using Asp.Versioning;
using KB.SPMS.API.Controllers;
using KB.SPMS.Service.Commons;
using KB.SPMS.Service.WorkOrders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KB.SPMS.API.Controllers.v1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}")]
[ApiExplorerSettings(GroupName = "v1")]
[Tags("Work Orders")]
public class WorkOrdersController : BaseController
{
    [HttpGet("work-orders")]
    [Authorize(Roles = "Administrator,Spare Parts Team,Engineer,Engineer Supervisor")]
    public async Task<ActionResult<BaseResponse>> Listworkorders([FromQuery] int? page = null, [FromQuery] int? pagesize = null, [FromQuery] string? search = null)
    {
        var result = await RunAsync<ActionResult, ListWorkOrdersRequest>(new ListWorkOrdersRequest
        {
            Page = page,
            PageSize = pagesize,
            Search = search
        });

        return result;
    }

    [HttpGet("work-orders/{workOrderNo}")]
    [Authorize(Roles = "Administrator,Spare Parts Team,Engineer,Engineer Supervisor")]
    public async Task<ActionResult<BaseResponse>> Getworkorderbyno([FromRoute] string workorderno)
    {
        var result = await RunAsync<ActionResult, GetWorkOrderByNoRequest>(new GetWorkOrderByNoRequest
        {
            WorkOrderNo = workorderno
        });

        return result;
    }

    [HttpGet("work-orders/{workOrderNo}/items")]
    [Authorize(Roles = "Administrator,Spare Parts Team,Engineer,Engineer Supervisor")]
    public async Task<ActionResult<BaseResponse>> Listworkorderitems([FromRoute] string workorderno)
    {
        var result = await RunAsync<ActionResult, ListWorkOrderItemsRequest>(new ListWorkOrderItemsRequest
        {
            WorkOrderNo = workorderno
        });

        return result;
    }

    [HttpGet("work-orders/{workOrderNo}/material-requisitions")]
    [Authorize(Roles = "Administrator,Spare Parts Team,Engineer,Engineer Supervisor")]
    public async Task<ActionResult<BaseResponse>> Listworkordermaterialrequisitions([FromRoute] string workorderno)
    {
        var result = await RunAsync<ActionResult, ListWorkOrderMaterialRequisitionsRequest>(new ListWorkOrderMaterialRequisitionsRequest
        {
            WorkOrderNo = workorderno
        });

        return result;
    }

    [HttpGet("work-orders/{workOrderNo}/qr")]
    [Authorize(Roles = "Administrator,Spare Parts Team,Engineer,Engineer Supervisor")]
    public async Task<ActionResult<BaseResponse>> Getworkorderqr([FromRoute] string workorderno)
    {
        var result = await RunAsync<ActionResult, GetWorkOrderQrRequest>(new GetWorkOrderQrRequest
        {
            WorkOrderNo = workorderno
        });

        return result;
    }
}
