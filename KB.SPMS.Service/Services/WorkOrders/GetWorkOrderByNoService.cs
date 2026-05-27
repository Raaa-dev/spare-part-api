using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.WorkOrders;

public class GetWorkOrderByNoService : SpmsCommandServiceBase<GetWorkOrderByNoRequest>
{
    public GetWorkOrderByNoService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(GetWorkOrderByNoRequest request)
    {
        var row = await _db.work_orders
            .AsNoTracking()
            .Where(workOrder => workOrder.sap_work_order_no == request.WorkOrderNo)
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
            .FirstOrDefaultAsync();

        if (row is null)
        {
            return new NotFoundObjectResult(Failure($"Work order '{request.WorkOrderNo}' was not found."));
        }

        return new OkObjectResult(Success(row));
    }
}
