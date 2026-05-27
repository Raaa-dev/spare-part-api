using System.Text;
using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.GoodsReceipts;

public class ExportGoodsReceiptsService : SpmsCommandServiceBase<ExportGoodsReceiptsRequest>
{
    public ExportGoodsReceiptsService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(ExportGoodsReceiptsRequest request)
    {
        var rows = await _db.goods_receipts
            .AsNoTracking()
            .OrderByDescending(item => item.created_at)
            .Select(item => new
            {
                item.gr_no,
                item.po_inbound_no,
                PurchaseOrderNo = item.purchase_order != null ? item.purchase_order.po_number : null,
                item.supplier_code,
                item.supplier_name,
                item.document_date,
                item.posting_date,
                item.status,
                item.sap_gr_no,
                item.created_at,
                item.posted_at,
                ItemCount = item.goods_receipt_items.Count,
                TotalReceivingQty = item.goods_receipt_items.Select(x => (decimal?)x.receiving_qty).Sum() ?? 0m
            })
            .ToListAsync();

        var csv = BuildCsv(
            ["GrNo", "PoInboundNo", "PurchaseOrderNo", "SupplierCode", "SupplierName", "DocumentDate", "PostingDate", "Status", "SapGrNo", "CreatedAtUtc", "PostedAtUtc", "ItemCount", "TotalReceivingQty"],
            rows.Select(item => new string?[]
            {
                item.gr_no,
                item.po_inbound_no,
                item.PurchaseOrderNo,
                item.supplier_code,
                item.supplier_name,
                item.document_date.ToString("yyyy-MM-dd"),
                item.posting_date.ToString("yyyy-MM-dd"),
                item.status,
                item.sap_gr_no,
                item.created_at.ToString("O"),
                item.posted_at?.ToString("O"),
                item.ItemCount.ToString(),
                item.TotalReceivingQty.ToString("0.###")
            }));

        return new FileContentResult(
            Encoding.UTF8.GetBytes(csv),
            "application/octet-stream")
        {
            FileDownloadName = $"goods-receipts-{DateTime.UtcNow:yyyyMMddHHmmss}.csv"
        };
    }
}
