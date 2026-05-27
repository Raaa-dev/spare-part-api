using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.PurchaseOrders;

public class GetPurchaseOrderByNoService : SpmsCommandServiceBase<GetPurchaseOrderByNoRequest>
{
    public GetPurchaseOrderByNoService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(GetPurchaseOrderByNoRequest request)
    {
        var header = await _db.purchase_orders
            .AsNoTracking()
            .Where(po => po.po_number == request.PoNo)
            .Select(po => new
            {
                Id = po.id,
                PoNumber = po.po_number,
                SourceType = po.source_type,
                SupplierCode = po.supplier_code,
                SupplierName = po.supplier_name,
                Plant = po.plant == null
                    ? null
                    : new { Id = po.plant.id, Code = po.plant.code, Name = po.plant.name },
                DeliveryDate = po.delivery_date,
                Status = po.status,
                CreatedAt = po.created_at,
                UpdatedAt = po.updated_at
            })
            .FirstOrDefaultAsync();

        if (header is null)
        {
            return new NotFoundObjectResult(Failure($"Purchase order '{request.PoNo}' was not found."));
        }

        var items = await _db.purchase_order_items
            .AsNoTracking()
            .Where(item => item.purchase_order.po_number == request.PoNo)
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
                OutstandingQty = item.outstanding_qty,
                DeliveryDate = item.delivery_date,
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
