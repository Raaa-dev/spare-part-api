using Asp.Versioning;
using KB.SPMS.API.Controllers;
using KB.SPMS.Service.Commons;
using KB.SPMS.Service.PurchaseOrders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KB.SPMS.API.Controllers.v1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}")]
[ApiExplorerSettings(GroupName = "v1")]
[Tags("Purchase Orders")]
public class PurchaseOrdersController : BaseController
{
    [HttpGet("purchase-orders")]
    [Authorize(Roles = "Administrator,Spare Parts Team")]
    public async Task<ActionResult<BaseResponse>> Listpurchaseorders([FromQuery] int? page = null, [FromQuery] int? pagesize = null, [FromQuery] string? search = null)
    {
        var result = await RunAsync<ActionResult, ListPurchaseOrdersRequest>(new ListPurchaseOrdersRequest
        {
            Page = page,
            PageSize = pagesize,
            Search = search
        });

        return result;
    }

    [HttpGet("purchase-orders/pending")]
    [Authorize(Roles = "Administrator,Spare Parts Team")]
    public async Task<ActionResult<BaseResponse>> Listpendingpurchaseorders()
    {
        var result = await RunAsync<ActionResult, ListPendingPurchaseOrdersRequest>(new ListPendingPurchaseOrdersRequest());
        return result;
    }

    [HttpGet("purchase-orders/{poNo}")]
    [Authorize(Roles = "Administrator,Spare Parts Team")]
    public async Task<ActionResult<BaseResponse>> Getpurchaseorderbyno([FromRoute] string pono)
    {
        var result = await RunAsync<ActionResult, GetPurchaseOrderByNoRequest>(new GetPurchaseOrderByNoRequest
        {
            PoNo = pono
        });

        return result;
    }

    [HttpGet("purchase-orders/{poNo}/items")]
    [Authorize(Roles = "Administrator,Spare Parts Team")]
    public async Task<ActionResult<BaseResponse>> Listpurchaseorderitems([FromRoute] string pono)
    {
        var result = await RunAsync<ActionResult, ListPurchaseOrderItemsRequest>(new ListPurchaseOrderItemsRequest
        {
            PoNo = pono
        });

        return result;
    }
}
