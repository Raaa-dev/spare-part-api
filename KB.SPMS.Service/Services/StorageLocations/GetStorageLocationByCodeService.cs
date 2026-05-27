using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.StorageLocations;

public class GetStorageLocationByCodeService : SpmsCommandServiceBase<GetStorageLocationByCodeRequest>
{
    public GetStorageLocationByCodeService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(GetStorageLocationByCodeRequest request)
    {
        var row = await _db.storage_locations
            .AsNoTracking()
            .Where(storage => storage.code == request.StorageCode)
            .Select(storage => new
            {
                Id = storage.id,
                Code = storage.code,
                Name = storage.name,
                LocationType = storage.location_type,
                IsActive = storage.is_active,
                Plant = new
                {
                    Id = storage.plant.id,
                    Code = storage.plant.code,
                    Name = storage.plant.name
                },
                BinCount = storage.bins.Count,
                MaterialCount = storage.inventory_balances.Select(balance => balance.material_id).Distinct().Count(),
                TotalQuantity = storage.inventory_balances.Select(balance => (decimal?)balance.quantity).Sum() ?? 0m,
                CreatedAt = storage.created_at,
                UpdatedAt = storage.updated_at
            })
            .FirstOrDefaultAsync();

        if (row is null)
        {
            return new NotFoundObjectResult(Failure($"Storage location '{request.StorageCode}' was not found."));
        }

        return new OkObjectResult(Success(row));
    }
}
