using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.Materials;

public class ListMaterialsService : SpmsCommandServiceBase<ListMaterialsRequest>
{
    public ListMaterialsService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(ListMaterialsRequest request)
    {
        var (safePage, safePageSize, skip) = NormalizePaging(request.Page, request.PageSize);
        var query = _db.materials.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var pattern = BuildLikePattern(request.Search);
            query = query.Where(material =>
                EF.Functions.ILike(material.code, pattern)
                || EF.Functions.ILike(material.short_name, pattern)
                || (material.description != null && EF.Functions.ILike(material.description, pattern)));
        }

        var total = await query.LongCountAsync();

        var rows = await query
            .OrderBy(material => material.code)
            .Skip(skip)
            .Take(safePageSize)
            .Select(material => new
            {
                Id = material.id,
                Code = material.code,
                ShortName = material.short_name,
                Description = material.description,
                Uom = material.uom,
                UnitPrice = material.unit_price,
                ImageUrl = material.image_url,
                IsActive = material.is_active,
                UpdatedAt = material.updated_at
            })
            .ToListAsync();

        return new OkObjectResult(Paged(rows.Select(item => (object)item).ToList(), total, safePage, safePageSize));
    }
}
