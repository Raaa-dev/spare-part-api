using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.WorkOrders;

public class ListWorkOrdersService : SpmsCommandServiceBase<ListWorkOrdersRequest>
{
    public ListWorkOrdersService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(ListWorkOrdersRequest request)
    {
        var (safePage, safePageSize, skip) = NormalizePaging(request.Page, request.PageSize);
        var query = _db.work_orders.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var pattern = BuildLikePattern(request.Search);
            query = query.Where(workOrder =>
                EF.Functions.ILike(workOrder.sap_work_order_no, pattern)
                || (workOrder.description != null && EF.Functions.ILike(workOrder.description, pattern))
                || (workOrder.notification_no != null && EF.Functions.ILike(workOrder.notification_no, pattern))
                || (workOrder.cost_center_code != null && EF.Functions.ILike(workOrder.cost_center_code, pattern))
                || (workOrder.cost_center_desc != null && EF.Functions.ILike(workOrder.cost_center_desc, pattern)));
        }

        var total = await query.LongCountAsync();

        var rows = await query
            .OrderByDescending(workOrder => workOrder.created_at)
            .Skip(skip)
            .Take(safePageSize)
            .Select(workOrder => new
            {
                Id = workOrder.id,
                WorkOrderNo = workOrder.sap_work_order_no,
                Description = workOrder.description,
                WorkOrderType = workOrder.work_order_type,
                SortField = workOrder.sort_field,
                CostCenterCode = workOrder.cost_center_code,
                CostCenterDesc = workOrder.cost_center_desc,
                NotificationNo = workOrder.notification_no,
                Status = workOrder.status,
                CreatedDate = workOrder.created_date,
                ClosedDate = workOrder.closed_date,
                CreatedAt = workOrder.created_at,
                UpdatedAt = workOrder.updated_at,
                ItemCount = workOrder.work_order_items.Count,
                MaterialRequisitionCount = workOrder.material_requisitions.Count
            })
            .ToListAsync();

        return new OkObjectResult(Paged(rows.Select(item => (object)item).ToList(), total, safePage, safePageSize));
    }
}
