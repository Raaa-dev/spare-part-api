using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.StorageLocations;

public class ListStorageLocationsService : SpmsCommandServiceBase<ListStorageLocationsRequest>
{
    public ListStorageLocationsService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(ListStorageLocationsRequest request)
    {
        var rows = await _db.storage_locations
            .AsNoTracking()
            .OrderBy(storage => storage.code)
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
                UpdatedAt = storage.updated_at
            })
            .ToListAsync();

        return new OkObjectResult(Success(rows));
    }
}
