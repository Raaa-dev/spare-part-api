using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.PurchaseOrders;

public class ListPendingPurchaseOrdersService : SpmsCommandServiceBase<ListPendingPurchaseOrdersRequest>
{
    public ListPendingPurchaseOrdersService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(ListPendingPurchaseOrdersRequest request)
    {
        var rows = await _db.purchase_orders
            .AsNoTracking()
            .Where(po => po.status != "CLOSED" && po.status != "COMPLETED" && po.status != "CANCELLED")
            .OrderBy(po => po.delivery_date)
            .ThenBy(po => po.po_number)
            .Select(po => new
            {
                Id = po.id,
                PoNumber = po.po_number,
                SourceType = po.source_type,
                SupplierCode = po.supplier_code,
                SupplierName = po.supplier_name,
                PlantCode = po.plant != null ? po.plant.code : null,
                DeliveryDate = po.delivery_date,
                Status = po.status,
                ItemCount = po.purchase_order_items.Count,
                TotalOutstandingQty = po.purchase_order_items.Select(item => (decimal?)item.outstanding_qty).Sum() ?? 0m
            })
            .ToListAsync();

        return new OkObjectResult(Success(rows));
    }
}
