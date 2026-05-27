using KB.SPMS.Service.Data;
using KB.SPMS.Service.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.Materials;

public class ExportMaterialQrService : SpmsCommandServiceBase<ExportMaterialQrRequest>
{
    public ExportMaterialQrService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(ExportMaterialQrRequest request)
    {
        var requestedCodes = request.MaterialCodes?
            .Where(code => !string.IsNullOrWhiteSpace(code))
            .Select(code => code.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        IQueryable<material> query = _db.materials.AsNoTracking();
        if (!request.IncludeInactive)
        {
            query = query.Where(item => item.is_active);
        }

        if (requestedCodes is { Length: > 0 })
        {
            query = query.Where(item => requestedCodes.Contains(item.code));
        }

        var rows = await query
            .OrderBy(item => item.code)
            .Take(500)
            .Select(item => new
            {
                item.code,
                item.short_name,
                item.uom,
                item.is_active
            })
            .ToListAsync();

        if (rows.Count == 0)
        {
            return new NotFoundObjectResult(Failure("No materials found for export."));
        }

        var lines = rows.Select(item =>
            $"MAT:{item.code} | NAME:{item.short_name} | UOM:{item.uom} | ACTIVE:{item.is_active}");

        var pdfBytes = BuildSimplePdf(
            "Material QR Export",
            lines);

        return new FileContentResult(pdfBytes, "application/pdf")
        {
            FileDownloadName = $"materials-qr-{DateTime.UtcNow:yyyyMMddHHmmss}.pdf"
        };
    }
}
