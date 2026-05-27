using KB.SPMS.Service.Data;
using KB.SPMS.Service.Data.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.GoodsReceipts;

public class CreateGoodsReceiptService : SpmsCommandServiceBase<CreateGoodsReceiptRequest>
{
    public CreateGoodsReceiptService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(CreateGoodsReceiptRequest request)
    {
        var currentUserId = await ResolveCurrentUserIdAsync();
        if (!currentUserId.HasValue)
        {
            return new BadRequestObjectResult(Failure("Current user is not mapped in app_users."));
        }

        if (string.IsNullOrWhiteSpace(request.PoInboundNo))
        {
            return new BadRequestObjectResult(Failure("poInboundNo is required."));
        }

        if (string.IsNullOrWhiteSpace(request.GrTempStorageCode))
        {
            return new BadRequestObjectResult(Failure("grTempStorageCode is required."));
        }

        if (request.Items.Count == 0)
        {
            return new BadRequestObjectResult(Failure("At least one goods receipt item is required."));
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
                .Where(purchaseOrder => purchaseOrder.po_number == purchaseOrderNo)
                .Select(purchaseOrder => (long?)purchaseOrder.id)
                .FirstOrDefaultAsync();

            if (!purchaseOrderId.HasValue)
            {
                return new BadRequestObjectResult(Failure($"Purchase order '{request.PurchaseOrderNo}' was not found."));
            }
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

        var now = DateTime.UtcNow;
        var grNo = await GenerateUniqueDocumentNoAsync("GR", candidate =>
            _db.goods_receipts.AsNoTracking().AnyAsync(goodsReceipt => goodsReceipt.gr_no == candidate));

        var goodsReceipt = new goods_receipt
        {
            gr_no = grNo,
            purchase_order_id = purchaseOrderId,
            po_inbound_no = request.PoInboundNo.Trim(),
            supplier_code = request.SupplierCode?.Trim(),
            supplier_name = request.SupplierName?.Trim(),
            gr_temp_storage_location_id = tempStorage.id,
            delivery_note = request.DeliveryNote?.Trim(),
            header_text = request.HeaderText?.Trim(),
            bill_of_lading = request.BillOfLading?.Trim(),
            document_date = request.DocumentDate ?? DateOnly.FromDateTime(DateTime.UtcNow),
            posting_date = request.PostingDate ?? DateOnly.FromDateTime(DateTime.UtcNow),
            status = "CREATED",
            remarks = request.Remarks?.Trim(),
            created_by_user_id = currentUserId.Value,
            created_at = now,
            updated_at = now
        };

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

        _db.goods_receipts.Add(goodsReceipt);
        await _db.SaveChangesAsync();

        return new ObjectResult(Success(new
        {
            Id = goodsReceipt.id,
            GrNo = goodsReceipt.gr_no,
            Status = goodsReceipt.status,
            ItemCount = goodsReceipt.goods_receipt_items.Count
        }, "Goods receipt created."))
        {
            StatusCode = StatusCodes.Status201Created
        };
    }
}
