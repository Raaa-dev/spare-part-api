using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.Reports;

public class GetStockMovementReportService : SpmsCommandServiceBase<GetStockMovementReportRequest>
{
    public GetStockMovementReportService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(GetStockMovementReportRequest request)
    {
        var rows = await _db.inventory_movements
            .AsNoTracking()
            .OrderByDescending(movement => movement.movement_at)
            .Take(500)
            .Select(movement => new
            {
                Id = movement.id,
                MovementType = movement.movement_type,
                ReferenceType = movement.reference_type,
                ReferenceId = movement.reference_id,
                MaterialCode = movement.material.code,
                MaterialName = movement.material.short_name,
                Quantity = movement.quantity,
                FromStorageCode = movement.from_storage_location != null ? movement.from_storage_location.code : null,
                FromBinCode = movement.from_bin != null ? movement.from_bin.code : null,
                ToStorageCode = movement.to_storage_location != null ? movement.to_storage_location.code : null,
                ToBinCode = movement.to_bin != null ? movement.to_bin.code : null,
                MovementAt = movement.movement_at,
                PerformedByUserId = movement.performed_by_user_id,
                Note = movement.note
            })
            .ToListAsync();

        return new OkObjectResult(Success(rows));
    }
}
