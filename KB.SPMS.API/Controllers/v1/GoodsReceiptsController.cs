using Asp.Versioning;
using KB.SPMS.API.Controllers;
using KB.SPMS.Service.Commons;
using KB.SPMS.Service.GoodsReceipts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KB.SPMS.API.Controllers.v1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}")]
[ApiExplorerSettings(GroupName = "v1")]
[Tags("Goods Receipts")]
public class GoodsReceiptsController : BaseController
{
    /// <summary>List goods receipt documents</summary>
    [HttpGet("goods-receipts")]
    [Authorize(Roles = "Administrator,Spare Parts Team")]
    public async Task<ActionResult<BaseResponse>> Listgoodsreceipts([FromQuery] int? page = null, [FromQuery] int? pagesize = null, [FromQuery] string? search = null)
    {
        var result = await RunAsync<ActionResult, ListGoodsReceiptsRequest>(new ListGoodsReceiptsRequest
        {
            Page = page,
            PageSize = pagesize,
            Search = search
        });

        return result;
    }

    /// <summary>Create goods receipt document</summary>
    [HttpPost("goods-receipts")]
    [Authorize(Roles = "Administrator,Spare Parts Team")]
    public async Task<ActionResult<BaseResponse>> Creategoodsreceipt([FromBody] GoodsReceiptUpsertRequest body)
    {
        var result = await RunAsync<ActionResult, CreateGoodsReceiptRequest>(new CreateGoodsReceiptRequest
        {
            PoInboundNo = body.PoInboundNo,
            PurchaseOrderNo = body.PurchaseOrderNo,
            SupplierCode = body.SupplierCode,
            SupplierName = body.SupplierName,
            GrTempStorageCode = body.GrTempStorageCode,
            DeliveryNote = body.DeliveryNote,
            HeaderText = body.HeaderText,
            BillOfLading = body.BillOfLading,
            DocumentDate = body.DocumentDate,
            PostingDate = body.PostingDate,
            Remarks = body.Remarks,
            Items = body.Items?.Select(item => new GoodsReceiptLineInput
            {
                MaterialCode = item.MaterialCode,
                ShortName = item.ShortName,
                Uom = item.Uom,
                OrderQty = item.OrderQty,
                ReceivingQty = item.ReceivingQty
            }).ToList() ?? []
        });

        return result;
    }

    /// <summary>Export goods receipt list</summary>
    [HttpGet("goods-receipts/export")]
    [Authorize(Roles = "Administrator,Spare Parts Team")]
    public async Task<IActionResult> Exportgoodsreceipts()
    {
        var result = await RunAsync<ActionResult, ExportGoodsReceiptsRequest>(new ExportGoodsReceiptsRequest());
        return (IActionResult)result;
    }

    /// <summary>Get goods receipt detail</summary>
    [HttpGet("goods-receipts/{grNo}")]
    [Authorize(Roles = "Administrator,Spare Parts Team")]
    public async Task<ActionResult<BaseResponse>> Getgoodsreceiptbyno([FromRoute] string grno)
    {
        var result = await RunAsync<ActionResult, GetGoodsReceiptByNoRequest>(new GetGoodsReceiptByNoRequest
        {
            GrNo = grno
        });

        return result;
    }

    /// <summary>Edit goods receipt (Created only)</summary>
    [HttpPut("goods-receipts/{grNo}")]
    [Authorize(Roles = "Administrator,Spare Parts Team")]
    public async Task<ActionResult<BaseResponse>> Updategoodsreceipt([FromRoute] string grno, [FromBody] GoodsReceiptUpsertRequest body)
    {
        var result = await RunAsync<ActionResult, UpdateGoodsReceiptRequest>(new UpdateGoodsReceiptRequest
        {
            GrNo = grno,
            PoInboundNo = body.PoInboundNo,
            PurchaseOrderNo = body.PurchaseOrderNo,
            SupplierCode = body.SupplierCode,
            SupplierName = body.SupplierName,
            GrTempStorageCode = body.GrTempStorageCode,
            DeliveryNote = body.DeliveryNote,
            HeaderText = body.HeaderText,
            BillOfLading = body.BillOfLading,
            DocumentDate = body.DocumentDate,
            PostingDate = body.PostingDate,
            Remarks = body.Remarks,
            Items = body.Items?.Select(item => new GoodsReceiptLineInput
            {
                MaterialCode = item.MaterialCode,
                ShortName = item.ShortName,
                Uom = item.Uom,
                OrderQty = item.OrderQty,
                ReceivingQty = item.ReceivingQty
            }).ToList() ?? []
        });

        return result;
    }

    /// <summary>Get goods receipt status and action history</summary>
    [HttpGet("goods-receipts/{grNo}/history")]
    [Authorize(Roles = "Administrator,Spare Parts Team")]
    public async Task<ActionResult<BaseResponse>> Getgoodsreceipthistory([FromRoute] string grno)
    {
        var result = await RunAsync<ActionResult, GetGoodsReceiptHistoryRequest>(new GetGoodsReceiptHistoryRequest
        {
            GrNo = grno
        });

        return result;
    }

    /// <summary>Post goods receipt to SAP (direct write-through)</summary>
    [HttpPost("goods-receipts/{grNo}/post")]
    [Authorize(Roles = "Administrator,Spare Parts Team")]
    public async Task<ActionResult<BaseResponse>> Postgoodsreceipt(
        [FromRoute] string grno,
        [FromHeader(Name = "X-Idempotency-Key")] string? xIdempotencyKey,
        [FromBody] GoodsReceiptPostRequest? body = null)
    {
        var result = await RunAsync<ActionResult, PostGoodsReceiptToSapRequest>(new PostGoodsReceiptToSapRequest
        {
            GrNo = grno,
            IdempotencyKey = string.IsNullOrWhiteSpace(xIdempotencyKey)
                ? body?.IdempotencyKey
                : xIdempotencyKey,
            Remarks = body?.Remarks
        });

        return result;
    }
}
