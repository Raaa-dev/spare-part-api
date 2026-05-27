using Asp.Versioning;
using KB.SPMS.API.Controllers;
using KB.SPMS.Service.Commons;
using KB.SPMS.Service.Transfers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KB.SPMS.API.Controllers.v1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}")]
[ApiExplorerSettings(GroupName = "v1")]
[Tags("Transfers")]
public class TransfersController : BaseController
{
    /// <summary>List transfer documents</summary>
    [HttpGet("transfers")]
    [Authorize(Roles = "Administrator,Spare Parts Team")]
    public async Task<ActionResult<BaseResponse>> Listtransfers([FromQuery] int? page = null, [FromQuery] int? pagesize = null, [FromQuery] string? search = null)
    {
        var result = await RunAsync<ActionResult, ListTransfersRequest>(new ListTransfersRequest
        {
            Page = page,
            PageSize = pagesize,
            Search = search
        });

        return result;
    }

    /// <summary>Create transfer document</summary>
    [HttpPost("transfers")]
    [Authorize(Roles = "Administrator,Spare Parts Team")]
    public async Task<ActionResult<BaseResponse>> Createtransfer([FromBody] TransferUpsertRequest body)
    {
        var result = await RunAsync<ActionResult, CreateTransferRequest>(new CreateTransferRequest
        {
            OriginType = body.OriginType,
            SourceStorageCode = body.SourceStorageCode,
            TargetStorageCode = body.TargetStorageCode,
            Remarks = body.Remarks,
            Items = body.Items?.Select(item => new TransferLineInput
            {
                MaterialCode = item.MaterialCode,
                ShortName = item.ShortName,
                Uom = item.Uom,
                SourceBinCode = item.SourceBinCode,
                ExpectedTargetBinCode = item.ExpectedTargetBinCode,
                TransferQty = item.TransferQty
            }).ToList() ?? []
        });

        return result;
    }

    /// <summary>Export transfer list</summary>
    [HttpGet("transfers/export")]
    [Authorize(Roles = "Administrator,Spare Parts Team")]
    public async Task<IActionResult> Exporttransfers()
    {
        var result = await RunAsync<ActionResult, ExportTransfersRequest>(new ExportTransfersRequest());
        return (IActionResult)result;
    }

    /// <summary>Delete transfer (Created only)</summary>
    [HttpDelete("transfers/{transferNo}")]
    [Authorize(Roles = "Administrator,Spare Parts Team")]
    public async Task<ActionResult<BaseResponse>> Deletetransfer([FromRoute] string transferno)
    {
        var result = await RunAsync<ActionResult, DeleteTransferRequest>(new DeleteTransferRequest
        {
            TransferNo = transferno
        });

        return result;
    }

    /// <summary>Get transfer detail</summary>
    [HttpGet("transfers/{transferNo}")]
    [Authorize(Roles = "Administrator,Spare Parts Team")]
    public async Task<ActionResult<BaseResponse>> Gettransferbyno([FromRoute] string transferno)
    {
        var result = await RunAsync<ActionResult, GetTransferByNoRequest>(new GetTransferByNoRequest
        {
            TransferNo = transferno
        });

        return result;
    }

    /// <summary>Edit transfer (Created only)</summary>
    [HttpPut("transfers/{transferNo}")]
    [Authorize(Roles = "Administrator,Spare Parts Team")]
    public async Task<ActionResult<BaseResponse>> Updatetransfer([FromRoute] string transferno, [FromBody] TransferUpsertRequest body)
    {
        var result = await RunAsync<ActionResult, UpdateTransferRequest>(new UpdateTransferRequest
        {
            TransferNo = transferno,
            OriginType = body.OriginType,
            SourceStorageCode = body.SourceStorageCode,
            TargetStorageCode = body.TargetStorageCode,
            Remarks = body.Remarks,
            Items = body.Items?.Select(item => new TransferLineInput
            {
                MaterialCode = item.MaterialCode,
                ShortName = item.ShortName,
                Uom = item.Uom,
                SourceBinCode = item.SourceBinCode,
                ExpectedTargetBinCode = item.ExpectedTargetBinCode,
                TransferQty = item.TransferQty
            }).ToList() ?? []
        });

        return result;
    }

    /// <summary>Remove transfer item (Created only)</summary>
    [HttpDelete("transfers/{transferNo}/items/{lineNo}")]
    [Authorize(Roles = "Administrator,Spare Parts Team")]
    public async Task<ActionResult<BaseResponse>> Deletetransferitem([FromRoute] string transferno, [FromRoute] int lineno)
    {
        var result = await RunAsync<ActionResult, DeleteTransferItemRequest>(new DeleteTransferItemRequest
        {
            TransferNo = transferno,
            LineNo = lineno
        });

        return result;
    }

    /// <summary>Validate and record target bin scan</summary>
    [HttpPost("transfers/{transferNo}/items/{lineNo}/scan-target-bin")]
    [Authorize(Roles = "Administrator,Spare Parts Team")]
    public async Task<ActionResult<BaseResponse>> Scantransfertargetbin(
        [FromRoute] string transferno,
        [FromRoute] int lineno,
        [FromBody] TransferScanTargetBinRequest body)
    {
        var result = await RunAsync<ActionResult, ScanTransferTargetBinRequest>(new ScanTransferTargetBinRequest
        {
            TransferNo = transferno,
            LineNo = lineno,
            ScannedBinCode = body.ScannedBinCode
        });

        return result;
    }

    /// <summary>Post transfer to SAP (direct write-through)</summary>
    [HttpPost("transfers/{transferNo}/post")]
    [Authorize(Roles = "Administrator,Spare Parts Team")]
    public async Task<ActionResult<BaseResponse>> Posttransfer(
        [FromRoute] string transferno,
        [FromHeader(Name = "X-Idempotency-Key")] string? xIdempotencyKey,
        [FromBody] TransferPostRequest? body = null)
    {
        var result = await RunAsync<ActionResult, PostTransferToSapRequest>(new PostTransferToSapRequest
        {
            TransferNo = transferno,
            IdempotencyKey = string.IsNullOrWhiteSpace(xIdempotencyKey)
                ? body?.IdempotencyKey
                : xIdempotencyKey,
            Remarks = body?.Remarks
        });

        return result;
    }
}
