using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.PurchaseOrders;

public class ListPurchaseOrdersService : SpmsCommandServiceBase<ListPurchaseOrdersRequest>
{
    public ListPurchaseOrdersService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(ListPurchaseOrdersRequest request)
    {
        var (safePage, safePageSize, skip) = NormalizePaging(request.Page, request.PageSize);
        var query = _db.purchase_orders.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var pattern = BuildLikePattern(request.Search);
            query = query.Where(po =>
                EF.Functions.ILike(po.po_number, pattern)
                || (po.supplier_name != null && EF.Functions.ILike(po.supplier_name, pattern))
                || (po.supplier_code != null && EF.Functions.ILike(po.supplier_code, pattern)));
        }

        var total = await query.LongCountAsync();

        var rows = await query
            .OrderByDescending(po => po.created_at)
            .Skip(skip)
            .Take(safePageSize)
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
                CreatedAt = po.created_at,
                UpdatedAt = po.updated_at,
                ItemCount = po.purchase_order_items.Count,
                TotalOrderQty = po.purchase_order_items.Select(item => (decimal?)item.order_qty).Sum() ?? 0m,
                TotalOutstandingQty = po.purchase_order_items.Select(item => (decimal?)item.outstanding_qty).Sum() ?? 0m
            })
            .ToListAsync();

        return new OkObjectResult(Paged(rows.Select(item => (object)item).ToList(), total, safePage, safePageSize));
    }
}
