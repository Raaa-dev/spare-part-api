using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.WorkOrders;

public class ListWorkOrderItemsService : SpmsCommandServiceBase<ListWorkOrderItemsRequest>
{
    public ListWorkOrderItemsService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(ListWorkOrderItemsRequest request)
    {
        var workOrderId = await _db.work_orders
            .AsNoTracking()
            .Where(workOrder => workOrder.sap_work_order_no == request.WorkOrderNo)
            .Select(workOrder => (long?)workOrder.id)
            .FirstOrDefaultAsync();

        if (!workOrderId.HasValue)
        {
            return new NotFoundObjectResult(Failure($"Work order '{request.WorkOrderNo}' was not found."));
        }

        var rows = await _db.work_order_items
            .AsNoTracking()
            .Where(item => item.work_order_id == workOrderId.Value)
            .OrderBy(item => item.line_no)
            .Select(item => new
            {
                Id = item.id,
                LineNo = item.line_no,
                MaterialId = item.material_id,
                MaterialCode = item.material_code,
                ShortName = item.short_name,
                ReqmntQty = item.reqmnt_qty,
                Uom = item.uom,
                UpdatedAt = item.updated_at
            })
            .ToListAsync();

        return new OkObjectResult(Success(rows));
    }
}
