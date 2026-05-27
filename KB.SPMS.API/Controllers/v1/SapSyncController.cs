using Asp.Versioning;
using KB.SPMS.API.Controllers;
using KB.SPMS.Service.Commons;
using KB.SPMS.Service.SapSync;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KB.SPMS.API.Controllers.v1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}")]
[ApiExplorerSettings(GroupName = "v1")]
[Tags("SAP Sync")]
public class SapSyncController : BaseController
{
    [HttpPost("sap-sync/goods-receipts/{grNo}/verify")]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult<BaseResponse>> Verifygoodsreceiptsapstatus([FromRoute] string grno)
    {
        var result = await RunAsync<ActionResult, VerifyGoodsReceiptSapStatusRequest>(
            new VerifyGoodsReceiptSapStatusRequest { GrNo = grno });

        return result;
    }

    [HttpPost("sap-sync/inventory/pull")]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult<BaseResponse>> Pullsapinventory()
    {
        var result = await RunAsync<ActionResult, PullSapInventoryRequest>(new PullSapInventoryRequest());
        return result;
    }

    [HttpGet("sap-sync/jobs")]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult<BaseResponse>> Listsapsyncjobs([FromQuery] int? page = null, [FromQuery] int? pagesize = null)
    {
        var result = await RunAsync<ActionResult, ListSapSyncJobsRequest>(new ListSapSyncJobsRequest
        {
            Page = page,
            PageSize = pagesize
        });

        return result;
    }

    [HttpGet("sap-sync/jobs/{jobId}")]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult<BaseResponse>> Getsapsyncjobbyid([FromRoute] long jobid)
    {
        var result = await RunAsync<ActionResult, GetSapSyncJobByIdRequest>(new GetSapSyncJobByIdRequest
        {
            JobId = jobid
        });

        return result;
    }

    [HttpPost("sap-sync/jobs/{jobId}")]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult<BaseResponse>> Retrysapsyncjob([FromRoute] long jobid)
    {
        var result = await RunAsync<ActionResult, RetrySapSyncJobRequest>(new RetrySapSyncJobRequest
        {
            JobId = jobid
        });

        return result;
    }

    [HttpPost("sap-sync/material-requisitions/{mrNo}/verify")]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult<BaseResponse>> Verifymaterialrequisitionsapstatus([FromRoute] string mrno)
    {
        var result = await RunAsync<ActionResult, VerifyMaterialRequisitionSapStatusRequest>(
            new VerifyMaterialRequisitionSapStatusRequest { MrNo = mrno });

        return result;
    }

    [HttpPost("sap-sync/materials/pull")]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult<BaseResponse>> Pullsapmaterials()
    {
        var result = await RunAsync<ActionResult, PullSapMaterialsRequest>(new PullSapMaterialsRequest());
        return result;
    }

    [HttpPost("sap-sync/purchase-orders/pull")]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult<BaseResponse>> Pullsappurchaseorders()
    {
        var result = await RunAsync<ActionResult, PullSapPurchaseOrdersRequest>(new PullSapPurchaseOrdersRequest());
        return result;
    }

    [HttpPost("sap-sync/storage-locations/pull")]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult<BaseResponse>> Pullsapstoragelocations()
    {
        var result = await RunAsync<ActionResult, PullSapStorageLocationsRequest>(new PullSapStorageLocationsRequest());
        return result;
    }

    [HttpPost("sap-sync/transfers/{transferNo}/verify")]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult<BaseResponse>> Verifytransfersapstatus([FromRoute] string transferno)
    {
        var result = await RunAsync<ActionResult, VerifyTransferSapStatusRequest>(
            new VerifyTransferSapStatusRequest { TransferNo = transferno });

        return result;
    }

    [HttpPost("sap-sync/work-orders/pull")]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult<BaseResponse>> Pullsapworkorders()
    {
        var result = await RunAsync<ActionResult, PullSapWorkOrdersRequest>(new PullSapWorkOrdersRequest());
        return result;
    }
}
