using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.Bins;

public class GetBinByCodeService : SpmsCommandServiceBase<GetBinByCodeRequest>
{
    public GetBinByCodeService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(GetBinByCodeRequest request)
    {
        var bins = await _db.bins
            .AsNoTracking()
            .Where(bin => bin.code == request.BinCode)
            .OrderBy(bin => bin.storage_location.code)
            .Select(bin => new
            {
                Id = bin.id,
                Code = bin.code,
                IsActive = bin.is_active,
                StorageLocationId = bin.storage_location_id,
                StorageCode = bin.storage_location.code,
                StorageName = bin.storage_location.name,
                PlantCode = bin.storage_location.plant.code,
                InventoryQuantity = bin.inventory_balances.Select(x => (decimal?)x.quantity).Sum() ?? 0m,
                UpdatedAt = bin.updated_at
            })
            .ToListAsync();

        if (bins.Count == 0)
        {
            return new NotFoundObjectResult(Failure($"Bin '{request.BinCode}' was not found."));
        }

        if (bins.Count == 1)
        {
            return new OkObjectResult(Success(bins[0]));
        }

        return new OkObjectResult(Success(new
        {
            MultipleMatches = true,
            Count = bins.Count,
            Items = bins
        }, "Bin code exists in multiple storage locations."));
    }
}
