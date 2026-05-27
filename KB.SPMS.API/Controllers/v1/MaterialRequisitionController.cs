using System.Security.Claims;
using Asp.Versioning;
using KB.SPMS.API.Controllers;
using KB.SPMS.Service.Commons;
using KB.SPMS.Service.MaterialRequisitions;
using KB.SPMS.Service.MaterialRequisitions.Post;
using KB.SPMS.Service.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KB.SPMS.API.Controllers.v1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}")]
[ApiExplorerSettings(GroupName = "v1")]
[Tags("Material Requisition")]
public class MaterialRequisitionController : BaseController
{
    [HttpPost("material-requisitions/{mrNo}/post")]
    [Authorize(Policy = AppPolicies.MaterialRequisitionPost)]
    public async Task<ActionResult<MaterialRequisitionPostResponse>> PostAsync(
        string mrNo,
        [FromBody] MaterialRequisitionPostBody body)
    {
        var idempotencyKey = Request.Headers.TryGetValue("X-Idempotency-Key", out var values)
            ? values.FirstOrDefault()
            : body.IdempotencyKey;

        var request = new MaterialRequisitionPostRequest
        {
            MrNo = mrNo,
            IdempotencyKey = idempotencyKey ?? string.Empty,
            Remarks = body.Remarks,
            PostedByExternalUserId = ResolveExternalUserId(User),
            PostedByName = ResolveDisplayName(User)
        };

        var result = await RunAsync<MaterialRequisitionPostResponse, MaterialRequisitionPostRequest>(request);
        return StatusCode((int)result.HttpStatusCode, result);
    }

    /// <summary>List material requisitions</summary>
    [HttpGet("material-requisitions")]
    [Authorize(Roles = "Administrator,Spare Parts Team,Engineer")]
    public async Task<ActionResult<BaseResponse>> Listmaterialrequisitions([FromQuery] int? page = null, [FromQuery] int? pagesize = null, [FromQuery] string? search = null)
    {
        var result = await RunAsync<ActionResult, ListMaterialRequisitionsRequest>(new ListMaterialRequisitionsRequest
        {
            Page = page,
            PageSize = pagesize,
            Search = search
        });

        return result;
    }

    /// <summary>Create material requisition</summary>
    [HttpPost("material-requisitions")]
    [Authorize(Roles = "Administrator,Spare Parts Team,Engineer")]
    public async Task<ActionResult<BaseResponse>> Creatematerialrequisition([FromBody] MaterialRequisitionUpsertRequest body)
    {
        var result = await RunAsync<ActionResult, CreateMaterialRequisitionRequest>(new CreateMaterialRequisitionRequest
        {
            WorkOrderNo = body.WorkOrderNo,
            EquipmentDesc = body.EquipmentDesc,
            CostCenterDesc = body.CostCenterDesc,
            Remarks = body.Remarks,
            Items = body.Items?.Select(item => new MaterialRequisitionLineInput
            {
                MaterialCode = item.MaterialCode,
                ShortName = item.ShortName,
                Uom = item.Uom,
                ReqmntQty = item.ReqmntQty,
                UsedQty = item.UsedQty,
                SourceStorageCode = item.SourceStorageCode,
                ExpectedBinCode = item.ExpectedBinCode
            }).ToList()
        });

        return result;
    }

    /// <summary>Export material requisition list</summary>
    [HttpGet("material-requisitions/export")]
    [Authorize(Roles = "Administrator,Spare Parts Team")]
    public async Task<IActionResult> Exportmaterialrequisitions()
    {
        var result = await RunAsync<ActionResult, ExportMaterialRequisitionsRequest>(new ExportMaterialRequisitionsRequest());
        return (IActionResult)result;
    }

    /// <summary>Delete material requisition</summary>
    [HttpDelete("material-requisitions/{mrNo}")]
    [Authorize(Roles = "Administrator,Spare Parts Team")]
    public async Task<ActionResult<BaseResponse>> Deletematerialrequisition([FromRoute] string mrno)
    {
        var result = await RunAsync<ActionResult, DeleteMaterialRequisitionRequest>(new DeleteMaterialRequisitionRequest
        {
            MrNo = mrno
        });

        return result;
    }

    /// <summary>Get material requisition detail</summary>
    [HttpGet("material-requisitions/{mrNo}")]
    [Authorize(Roles = "Administrator,Spare Parts Team,Engineer")]
    public async Task<ActionResult<BaseResponse>> Getmaterialrequisitionbyno([FromRoute] string mrno)
    {
        var result = await RunAsync<ActionResult, GetMaterialRequisitionByNoRequest>(new GetMaterialRequisitionByNoRequest
        {
            MrNo = mrno
        });

        return result;
    }

    /// <summary>Edit material requisition</summary>
    [HttpPut("material-requisitions/{mrNo}")]
    [Authorize(Roles = "Administrator,Spare Parts Team")]
    public async Task<ActionResult<BaseResponse>> Updatematerialrequisition([FromRoute] string mrno, [FromBody] MaterialRequisitionUpsertRequest body)
    {
        var result = await RunAsync<ActionResult, UpdateMaterialRequisitionRequest>(new UpdateMaterialRequisitionRequest
        {
            MrNo = mrno,
            WorkOrderNo = body.WorkOrderNo,
            EquipmentDesc = body.EquipmentDesc,
            CostCenterDesc = body.CostCenterDesc,
            Remarks = body.Remarks,
            Items = body.Items?.Select(item => new MaterialRequisitionLineInput
            {
                MaterialCode = item.MaterialCode,
                ShortName = item.ShortName,
                Uom = item.Uom,
                ReqmntQty = item.ReqmntQty,
                UsedQty = item.UsedQty,
                SourceStorageCode = item.SourceStorageCode,
                ExpectedBinCode = item.ExpectedBinCode
            }).ToList()
        });

        return result;
    }

    /// <summary>Confirm material requisition (Created -> Received)</summary>
    [HttpPost("material-requisitions/{mrNo}/confirm")]
    [Authorize(Roles = "Administrator,Engineer")]
    public async Task<ActionResult<BaseResponse>> Confirmmaterialrequisition([FromRoute] string mrno, [FromBody] object? body = null)
    {
        var result = await RunAsync<ActionResult, ConfirmMaterialRequisitionRequest>(new ConfirmMaterialRequisitionRequest
        {
            MrNo = mrno
        });

        return result;
    }

    /// <summary>Scan and add MR item line</summary>
    [HttpPost("material-requisitions/{mrNo}/items/scan")]
    [Authorize(Roles = "Administrator,Spare Parts Team,Engineer")]
    public async Task<ActionResult<BaseResponse>> Scanmaterialrequisitionitem([FromRoute] string mrno, [FromBody] MrScanItemRequest body)
    {
        var result = await RunAsync<ActionResult, ScanMaterialRequisitionItemRequest>(new ScanMaterialRequisitionItemRequest
        {
            MrNo = mrno,
            BinCode = body.BinCode,
            MaterialCode = body.MaterialCode,
            ReqmntQty = body.ReqmntQty
        });

        return result;
    }

    /// <summary>Update used quantity</summary>
    [HttpPatch("material-requisitions/{mrNo}/items/{lineNo}/used-qty")]
    [Authorize(Roles = "Administrator,Spare Parts Team,Engineer")]
    public async Task<ActionResult<BaseResponse>> Updatematerialrequisitionusedqty(
        [FromRoute] string mrno,
        [FromRoute] int lineno,
        [FromBody] UsedQtyRequest body)
    {
        var result = await RunAsync<ActionResult, UpdateMaterialRequisitionUsedQtyRequest>(new UpdateMaterialRequisitionUsedQtyRequest
        {
            MrNo = mrno,
            LineNo = lineno,
            UsedQty = body.UsedQty
        });

        return result;
    }

    private static string? ResolveExternalUserId(ClaimsPrincipal principal)
    {
        return principal.FindFirst("sub")?.Value
               ?? principal.FindFirst("uid")?.Value
               ?? principal.FindFirst("user_id")?.Value
               ?? principal.FindFirst("oid")?.Value;
    }

    private static string? ResolveDisplayName(ClaimsPrincipal principal)
    {
        return principal.FindFirst("name")?.Value
               ?? principal.FindFirst("preferred_username")?.Value
               ?? principal.Identity?.Name;
    }
}

public class MaterialRequisitionPostBody
{
    public string? IdempotencyKey { get; set; }

    public string? Remarks { get; set; }
}
