using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.Inventory;

public class ListInventoryByStorageCodeService : SpmsCommandServiceBase<ListInventoryByStorageCodeRequest>
{
    public ListInventoryByStorageCodeService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(ListInventoryByStorageCodeRequest request)
    {
        var storage = await _db.storage_locations
            .AsNoTracking()
            .Where(location => location.code == request.StorageCode)
            .Select(location => new { location.id, location.code, location.name })
            .FirstOrDefaultAsync();

        if (storage is null)
        {
            return new NotFoundObjectResult(Failure($"Storage location '{request.StorageCode}' was not found."));
        }

        var rows = await _db.inventory_balances
            .AsNoTracking()
            .Where(balance => balance.storage_location_id == storage.id)
            .OrderBy(balance => balance.material.code)
            .ThenBy(balance => balance.bin != null ? balance.bin.code : "")
            .Select(balance => new
            {
                MaterialId = balance.material_id,
                MaterialCode = balance.material.code,
                MaterialName = balance.material.short_name,
                Uom = balance.material.uom,
                BinId = balance.bin_id,
                BinCode = balance.bin != null ? balance.bin.code : null,
                Quantity = balance.quantity,
                LastMovementAt = balance.last_movement_at,
                UpdatedAt = balance.updated_at
            })
            .ToListAsync();

        return new OkObjectResult(Success(new
        {
            Storage = storage,
            Items = rows
        }));
    }
}
