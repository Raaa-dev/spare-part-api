using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.Reports;

public class GetMaterialConsumptionReportService : SpmsCommandServiceBase<GetMaterialConsumptionReportRequest>
{
    public GetMaterialConsumptionReportService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(GetMaterialConsumptionReportRequest request)
    {
        var rows = await _db.inventory_movements
            .AsNoTracking()
            .Where(movement => movement.movement_type == "ISSUE" || movement.movement_type == "CONSUME")
            .GroupBy(movement => new { movement.material.id, movement.material.code, movement.material.short_name, movement.material.uom })
            .Select(group => new
            {
                MaterialId = group.Key.id,
                MaterialCode = group.Key.code,
                MaterialName = group.Key.short_name,
                Uom = group.Key.uom,
                TotalIssuedQty = group.Sum(movement => movement.quantity),
                MovementCount = group.Count(),
                LastMovementAt = group.Max(movement => movement.movement_at)
            })
            .OrderByDescending(row => row.TotalIssuedQty)
            .Take(500)
            .ToListAsync();

        return new OkObjectResult(Success(rows));
    }
}
