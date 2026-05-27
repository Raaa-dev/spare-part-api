using System.Text;
using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.MaterialRequisitions;

public class ExportMaterialRequisitionsService : SpmsCommandServiceBase<ExportMaterialRequisitionsRequest>
{
    public ExportMaterialRequisitionsService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(ExportMaterialRequisitionsRequest request)
    {
        var rows = await _db.material_requisitions
            .AsNoTracking()
            .OrderByDescending(item => item.created_at)
            .Select(item => new
            {
                item.mr_no,
                WorkOrderNo = item.work_order.sap_work_order_no,
                item.gi_no,
                item.status,
                item.equipment_desc,
                item.cost_center_desc,
                item.sap_gi_no,
                item.created_at,
                item.received_at,
                item.posted_at,
                ItemCount = item.material_requisition_items.Count,
                TotalReqmntQty = item.material_requisition_items.Select(x => (decimal?)x.reqmnt_qty).Sum() ?? 0m,
                TotalUsedQty = item.material_requisition_items.Select(x => x.used_qty ?? 0m).Sum()
            })
            .ToListAsync();

        var csv = BuildCsv(
            ["MrNo", "WorkOrderNo", "GiNo", "Status", "EquipmentDesc", "CostCenterDesc", "SapGiNo", "CreatedAtUtc", "ReceivedAtUtc", "PostedAtUtc", "ItemCount", "TotalReqmntQty", "TotalUsedQty"],
            rows.Select(item => new string?[]
            {
                item.mr_no,
                item.WorkOrderNo,
                item.gi_no,
                item.status,
                item.equipment_desc,
                item.cost_center_desc,
                item.sap_gi_no,
                item.created_at.ToString("O"),
                item.received_at?.ToString("O"),
                item.posted_at?.ToString("O"),
                item.ItemCount.ToString(),
                item.TotalReqmntQty.ToString("0.###"),
                item.TotalUsedQty.ToString("0.###")
            }));

        return new FileContentResult(
            Encoding.UTF8.GetBytes(csv),
            "application/octet-stream")
        {
            FileDownloadName = $"material-requisitions-{DateTime.UtcNow:yyyyMMddHHmmss}.csv"
        };
    }
}
