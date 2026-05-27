using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.Inventory;

public class ListInventoryMovementsService : SpmsCommandServiceBase<ListInventoryMovementsRequest>
{
    public ListInventoryMovementsService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(ListInventoryMovementsRequest request)
    {
        var (safePage, safePageSize, skip) = NormalizePaging(request.Page, request.PageSize);

        var query = _db.inventory_movements.AsNoTracking();
        var total = await query.LongCountAsync();

        var rows = await query
            .OrderByDescending(movement => movement.movement_at)
            .Skip(skip)
            .Take(safePageSize)
            .Select(movement => new
            {
                Id = movement.id,
                MovementType = movement.movement_type,
                ReferenceType = movement.reference_type,
                ReferenceId = movement.reference_id,
                Material = new
                {
                    Id = movement.material.id,
                    Code = movement.material.code,
                    ShortName = movement.material.short_name,
                    Uom = movement.material.uom
                },
                FromStorage = movement.from_storage_location == null
                    ? null
                    : new
                    {
                        Id = movement.from_storage_location.id,
                        Code = movement.from_storage_location.code,
                        Name = movement.from_storage_location.name
                    },
                FromBin = movement.from_bin == null
                    ? null
                    : new { Id = movement.from_bin.id, Code = movement.from_bin.code },
                ToStorage = movement.to_storage_location == null
                    ? null
                    : new
                    {
                        Id = movement.to_storage_location.id,
                        Code = movement.to_storage_location.code,
                        Name = movement.to_storage_location.name
                    },
                ToBin = movement.to_bin == null
                    ? null
                    : new { Id = movement.to_bin.id, Code = movement.to_bin.code },
                Quantity = movement.quantity,
                MovementAt = movement.movement_at,
                PerformedByUserId = movement.performed_by_user_id,
                Note = movement.note
            })
            .ToListAsync();

        return new OkObjectResult(Paged(rows.Select(item => (object)item).ToList(), total, safePage, safePageSize));
    }
}
