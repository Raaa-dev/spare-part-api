using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.Materials;

public class GetMaterialByCodeService : SpmsCommandServiceBase<GetMaterialByCodeRequest>
{
    public GetMaterialByCodeService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(GetMaterialByCodeRequest request)
    {
        var material = await _db.materials
            .AsNoTracking()
            .Where(item => item.code == request.MaterialCode)
            .Select(item => new
            {
                Id = item.id,
                Code = item.code,
                ShortName = item.short_name,
                Description = item.description,
                Uom = item.uom,
                UnitPrice = item.unit_price,
                ImageUrl = item.image_url,
                IsActive = item.is_active,
                CreatedAt = item.created_at,
                UpdatedAt = item.updated_at
            })
            .FirstOrDefaultAsync();

        if (material is null)
        {
            return new NotFoundObjectResult(Failure($"Material '{request.MaterialCode}' was not found."));
        }

        var defaultBins = await _db.material_default_bins
            .AsNoTracking()
            .Where(map => map.material.code == request.MaterialCode)
            .OrderByDescending(map => map.is_primary)
            .ThenBy(map => map.bin.storage_location.code)
            .ThenBy(map => map.bin.code)
            .Select(map => new
            {
                BinId = map.bin_id,
                BinCode = map.bin.code,
                StorageLocationId = map.bin.storage_location_id,
                StorageCode = map.bin.storage_location.code,
                StorageName = map.bin.storage_location.name,
                IsPrimary = map.is_primary
            })
            .ToListAsync();

        return new OkObjectResult(Success(new
        {
            Material = material,
            DefaultBins = defaultBins
        }));
    }
}
