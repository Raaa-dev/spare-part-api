using KB.SPMS.Service.Data;
using KB.SPMS.Service.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.GoodsReceipts;

public class UpdateGoodsReceiptService : SpmsCommandServiceBase<UpdateGoodsReceiptRequest>
{
    public UpdateGoodsReceiptService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(UpdateGoodsReceiptRequest request)
    {
        var grNo = request.GrNo?.Trim() ?? string.Empty;

        var goodsReceipt = await _db.goods_receipts
            .Include(row => row.goods_receipt_items)
            .FirstOrDefaultAsync(row => row.gr_no == grNo);

        if (goodsReceipt is null)
        {
            return new NotFoundObjectResult(Failure($"Goods receipt '{grNo}' was not found."));
        }

        if (!string.Equals(goodsReceipt.status, "CREATED", StringComparison.OrdinalIgnoreCase))
        {
            return new ConflictObjectResult(Failure($"Goods receipt '{grNo}' can only be edited in CREATED status."));
        }

        if (string.IsNullOrWhiteSpace(request.PoInboundNo))
        {
            return new BadRequestObjectResult(Failure("poInboundNo is required."));
        }

        if (string.IsNullOrWhiteSpace(request.GrTempStorageCode))
        {
            return new BadRequestObjectResult(Failure("grTempStorageCode is required."));
        }

        var tempStorageCode = request.GrTempStorageCode.Trim();
        var tempStorage = await _db.storage_locations
            .AsNoTracking()
            .FirstOrDefaultAsync(location => location.code == tempStorageCode);

        if (tempStorage is null)
        {
            return new BadRequestObjectResult(Failure($"Storage location '{request.GrTempStorageCode}' was not found."));
        }

        long? purchaseOrderId = null;
        if (!string.IsNullOrWhiteSpace(request.PurchaseOrderNo))
        {
            var purchaseOrderNo = request.PurchaseOrderNo.Trim();
            purchaseOrderId = await _db.purchase_orders
                .AsNoTracking()
                .Where(po => po.po_number == purchaseOrderNo)
                .Select(po => (long?)po.id)
                .FirstOrDefaultAsync();

            if (!purchaseOrderId.HasValue)
            {
                return new BadRequestObjectResult(Failure($"Purchase order '{request.PurchaseOrderNo}' was not found."));
            }
        }

        if (request.Items.Count == 0)
        {
            return new BadRequestObjectResult(Failure("At least one goods receipt item is required."));
        }

        var materialCodes = request.Items
            .Select(item => item.MaterialCode?.Trim())
            .Where(code => !string.IsNullOrWhiteSpace(code))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        var materials = await _db.materials
            .AsNoTracking()
            .Where(material => materialCodes.Contains(material.code))
            .ToDictionaryAsync(material => material.code, StringComparer.OrdinalIgnoreCase);

        goodsReceipt.purchase_order_id = purchaseOrderId;
        goodsReceipt.po_inbound_no = request.PoInboundNo.Trim();
        goodsReceipt.supplier_code = request.SupplierCode?.Trim();
        goodsReceipt.supplier_name = request.SupplierName?.Trim();
        goodsReceipt.gr_temp_storage_location_id = tempStorage.id;
        goodsReceipt.delivery_note = request.DeliveryNote?.Trim();
        goodsReceipt.header_text = request.HeaderText?.Trim();
        goodsReceipt.bill_of_lading = request.BillOfLading?.Trim();
        goodsReceipt.document_date = request.DocumentDate ?? goodsReceipt.document_date;
        goodsReceipt.posting_date = request.PostingDate ?? goodsReceipt.posting_date;
        goodsReceipt.remarks = request.Remarks?.Trim();
        goodsReceipt.updated_at = DateTime.UtcNow;

        _db.goods_receipt_items.RemoveRange(goodsReceipt.goods_receipt_items);
        goodsReceipt.goods_receipt_items.Clear();

        var now = DateTime.UtcNow;
        var lineNo = 1;
        foreach (var item in request.Items)
        {
            if (item.ReceivingQty <= 0)
            {
                return new BadRequestObjectResult(Failure($"receivingQty must be greater than 0 (line {lineNo})."));
            }

            if (string.IsNullOrWhiteSpace(item.MaterialCode))
            {
                return new BadRequestObjectResult(Failure($"materialCode is required (line {lineNo})."));
            }

            var materialCode = item.MaterialCode.Trim();
            if (!materials.TryGetValue(materialCode, out var material))
            {
                return new BadRequestObjectResult(Failure($"Material '{item.MaterialCode}' was not found (line {lineNo})."));
            }

            goodsReceipt.goods_receipt_items.Add(new goods_receipt_item
            {
                line_no = lineNo,
                material_id = material.id,
                material_code = material.code,
                short_name = item.ShortName?.Trim() ?? material.short_name,
                uom = item.Uom?.Trim() ?? material.uom,
                order_qty = item.OrderQty,
                receiving_qty = item.ReceivingQty,
                created_at = now,
                updated_at = now
            });

            lineNo++;
        }

        await _db.SaveChangesAsync();

        return new OkObjectResult(Success(new
        {
            Id = goodsReceipt.id,
            GrNo = goodsReceipt.gr_no,
            Status = goodsReceipt.status,
            ItemCount = goodsReceipt.goods_receipt_items.Count
        }, "Goods receipt updated."));
    }
}
