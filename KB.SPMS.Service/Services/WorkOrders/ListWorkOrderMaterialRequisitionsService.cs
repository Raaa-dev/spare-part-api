using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.WorkOrders;

public class ListWorkOrderMaterialRequisitionsService : SpmsCommandServiceBase<ListWorkOrderMaterialRequisitionsRequest>
{
    public ListWorkOrderMaterialRequisitionsService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(ListWorkOrderMaterialRequisitionsRequest request)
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

        var rows = await _db.material_requisitions
            .AsNoTracking()
            .Where(mr => mr.work_order_id == workOrderId.Value)
            .OrderByDescending(mr => mr.created_at)
            .Select(mr => new
            {
                Id = mr.id,
                MrNo = mr.mr_no,
                GiNo = mr.gi_no,
                Status = mr.status,
                EquipmentDesc = mr.equipment_desc,
                CostCenterDesc = mr.cost_center_desc,
                CreatedAt = mr.created_at,
                PostedAt = mr.posted_at,
                ItemCount = mr.material_requisition_items.Count,
                TotalReqmntQty = mr.material_requisition_items.Select(item => (decimal?)item.reqmnt_qty).Sum() ?? 0m,
                TotalUsedQty = mr.material_requisition_items.Select(item => item.used_qty ?? 0m).Sum()
            })
            .ToListAsync();

        return new OkObjectResult(Success(rows));
    }
}
