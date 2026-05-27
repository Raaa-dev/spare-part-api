using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.GoodsReceipts;

public class GetGoodsReceiptByNoService : SpmsCommandServiceBase<GetGoodsReceiptByNoRequest>
{
    public GetGoodsReceiptByNoService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(GetGoodsReceiptByNoRequest request)
    {
        var grNo = request.GrNo?.Trim() ?? string.Empty;

        var header = await _db.goods_receipts
            .AsNoTracking()
            .Where(goodsReceipt => goodsReceipt.gr_no == grNo)
            .Select(goodsReceipt => new
            {
                Id = goodsReceipt.id,
                GrNo = goodsReceipt.gr_no,
                PoInboundNo = goodsReceipt.po_inbound_no,
                PurchaseOrderNo = goodsReceipt.purchase_order != null ? goodsReceipt.purchase_order.po_number : null,
                SupplierCode = goodsReceipt.supplier_code,
                SupplierName = goodsReceipt.supplier_name,
                TempStorageLocation = new
                {
                    Id = goodsReceipt.gr_temp_storage_location.id,
                    Code = goodsReceipt.gr_temp_storage_location.code,
                    Name = goodsReceipt.gr_temp_storage_location.name
                },
                DeliveryNote = goodsReceipt.delivery_note,
                HeaderText = goodsReceipt.header_text,
                BillOfLading = goodsReceipt.bill_of_lading,
                DocumentDate = goodsReceipt.document_date,
                PostingDate = goodsReceipt.posting_date,
                Status = goodsReceipt.status,
                Remarks = goodsReceipt.remarks,
                SapGrNo = goodsReceipt.sap_gr_no,
                SapResponse = goodsReceipt.sap_response,
                CreatedByUserId = goodsReceipt.created_by_user_id,
                PostedByUserId = goodsReceipt.posted_by_user_id,
                CreatedAt = goodsReceipt.created_at,
                PostedAt = goodsReceipt.posted_at,
                UpdatedAt = goodsReceipt.updated_at
            })
            .FirstOrDefaultAsync();

        if (header is null)
        {
            return new NotFoundObjectResult(Failure($"Goods receipt '{grNo}' was not found."));
        }

        var items = await _db.goods_receipt_items
            .AsNoTracking()
            .Where(item => item.goods_receipt.gr_no == grNo)
            .OrderBy(item => item.line_no)
            .Select(item => new
            {
                Id = item.id,
                LineNo = item.line_no,
                MaterialId = item.material_id,
                MaterialCode = item.material_code,
                ShortName = item.short_name,
                Uom = item.uom,
                OrderQty = item.order_qty,
                ReceivingQty = item.receiving_qty,
                UpdatedAt = item.updated_at
            })
            .ToListAsync();

        return new OkObjectResult(Success(new
        {
            Header = header,
            Items = items
        }));
    }
}
