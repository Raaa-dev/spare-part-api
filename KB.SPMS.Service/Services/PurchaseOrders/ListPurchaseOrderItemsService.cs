using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.PurchaseOrders;

public class ListPurchaseOrderItemsService : SpmsCommandServiceBase<ListPurchaseOrderItemsRequest>
{
    public ListPurchaseOrderItemsService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(ListPurchaseOrderItemsRequest request)
    {
        var exists = await _db.purchase_orders
            .AsNoTracking()
            .AnyAsync(po => po.po_number == request.PoNo);

        if (!exists)
        {
            return new NotFoundObjectResult(Failure($"Purchase order '{request.PoNo}' was not found."));
        }

        var rows = await _db.purchase_order_items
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

        return new OkObjectResult(Success(rows));
    }
}
