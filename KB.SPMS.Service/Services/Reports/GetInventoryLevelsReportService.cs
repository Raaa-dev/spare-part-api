using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.Reports;

public class GetInventoryLevelsReportService : SpmsCommandServiceBase<GetInventoryLevelsReportRequest>
{
    public GetInventoryLevelsReportService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(GetInventoryLevelsReportRequest request)
    {
        var rows = await _db.inventory_balances
            .AsNoTracking()
            .OrderByDescending(balance => balance.quantity)
            .ThenBy(balance => balance.material.code)
            .Take(500)
            .Select(balance => new
            {
                MaterialCode = balance.material.code,
                MaterialName = balance.material.short_name,
                Uom = balance.material.uom,
                StorageCode = balance.storage_location.code,
                StorageName = balance.storage_location.name,
                BinCode = balance.bin != null ? balance.bin.code : null,
                Quantity = balance.quantity,
                LastMovementAt = balance.last_movement_at,
                UpdatedAt = balance.updated_at
            })
            .ToListAsync();

        return new OkObjectResult(Success(rows));
    }
}
