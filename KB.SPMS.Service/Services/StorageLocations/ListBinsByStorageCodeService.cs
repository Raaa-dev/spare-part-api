using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.StorageLocations;

public class ListBinsByStorageCodeService : SpmsCommandServiceBase<ListBinsByStorageCodeRequest>
{
    public ListBinsByStorageCodeService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(ListBinsByStorageCodeRequest request)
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

        var rows = await _db.bins
            .AsNoTracking()
            .Where(bin => bin.storage_location_id == storage.id)
            .OrderBy(bin => bin.code)
            .Select(bin => new
            {
                Id = bin.id,
                Code = bin.code,
                IsActive = bin.is_active,
                InventoryQuantity = bin.inventory_balances.Select(balance => (decimal?)balance.quantity).Sum() ?? 0m,
                UpdatedAt = bin.updated_at
            })
            .ToListAsync();

        return new OkObjectResult(Success(new
        {
            Storage = storage,
            Bins = rows
        }));
    }
}
