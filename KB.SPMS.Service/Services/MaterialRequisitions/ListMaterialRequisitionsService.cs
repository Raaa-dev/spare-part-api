using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.MaterialRequisitions;

public class ListMaterialRequisitionsService : SpmsCommandServiceBase<ListMaterialRequisitionsRequest>
{
    public ListMaterialRequisitionsService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(ListMaterialRequisitionsRequest request)
    {
        var (safePage, safePageSize, skip) = NormalizePaging(request.Page, request.PageSize);
        var query = _db.material_requisitions.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var pattern = BuildLikePattern(request.Search);
            query = query.Where(materialRequisition =>
                EF.Functions.ILike(materialRequisition.mr_no, pattern)
                || (materialRequisition.gi_no != null && EF.Functions.ILike(materialRequisition.gi_no, pattern))
                || (materialRequisition.equipment_desc != null && EF.Functions.ILike(materialRequisition.equipment_desc, pattern))
                || EF.Functions.ILike(materialRequisition.work_order.sap_work_order_no, pattern));
        }

        var total = await query.LongCountAsync();

        var rows = await query
            .OrderByDescending(materialRequisition => materialRequisition.created_at)
            .Skip(skip)
            .Take(safePageSize)
            .Select(materialRequisition => new
            {
                Id = materialRequisition.id,
                MrNo = materialRequisition.mr_no,
                WorkOrderNo = materialRequisition.work_order.sap_work_order_no,
                GiNo = materialRequisition.gi_no,
                Status = materialRequisition.status,
                EquipmentDesc = materialRequisition.equipment_desc,
                CostCenterDesc = materialRequisition.cost_center_desc,
                Remarks = materialRequisition.remarks,
                SapGiNo = materialRequisition.sap_gi_no,
                CreatedByUserId = materialRequisition.created_by_user_id,
                ReceivedByUserId = materialRequisition.received_by_user_id,
                PostedByUserId = materialRequisition.posted_by_user_id,
                CreatedAt = materialRequisition.created_at,
                ReceivedAt = materialRequisition.received_at,
                PostedAt = materialRequisition.posted_at,
                ItemCount = materialRequisition.material_requisition_items.Count,
                TotalReqmntQty = materialRequisition.material_requisition_items.Select(item => (decimal?)item.reqmnt_qty).Sum() ?? 0m,
                TotalUsedQty = materialRequisition.material_requisition_items.Select(item => item.used_qty ?? 0m).Sum()
            })
            .ToListAsync();

        return new OkObjectResult(Paged(rows.Select(item => (object)item).ToList(), total, safePage, safePageSize));
    }
}
