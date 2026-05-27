using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.Inventory;

public class GetInventoryStorageLocationsService : SpmsCommandServiceBase<GetInventoryStorageLocationsRequest>
{
    public GetInventoryStorageLocationsService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(GetInventoryStorageLocationsRequest request)
    {
        var rows = await _db.storage_locations
            .AsNoTracking()
            .OrderBy(storage => storage.code)
            .Select(storage => new
            {
                Id = storage.id,
                Code = storage.code,
                Name = storage.name,
                Type = storage.location_type,
                PlantCode = storage.plant.code,
                PlantName = storage.plant.name,
                MaterialCount = storage.inventory_balances.Select(balance => balance.material_id).Distinct().Count(),
                BinCount = storage.inventory_balances.Where(balance => balance.bin_id != null).Select(balance => balance.bin_id).Distinct().Count(),
                TotalQuantity = storage.inventory_balances.Select(balance => (decimal?)balance.quantity).Sum() ?? 0m,
                UpdatedAt = storage.updated_at
            })
            .ToListAsync();

        return new OkObjectResult(Success(rows));
    }
}
