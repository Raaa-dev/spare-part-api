using KB.SPMS.Service.Data;
using KB.SPMS.Service.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.Bins;

public class ExportBinQrService : SpmsCommandServiceBase<ExportBinQrRequest>
{
    public ExportBinQrService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(ExportBinQrRequest request)
    {
        var requestedCodes = request.BinCodes?
            .Where(code => !string.IsNullOrWhiteSpace(code))
            .Select(code => code.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        IQueryable<bin> query = _db.bins.AsNoTracking();
        if (!request.IncludeInactive)
        {
            query = query.Where(item => item.is_active);
        }

        if (requestedCodes is { Length: > 0 })
        {
            query = query.Where(item => requestedCodes.Contains(item.code));
        }

        var rows = await query
            .OrderBy(item => item.storage_location.code)
            .ThenBy(item => item.code)
            .Take(500)
            .Select(item => new
            {
                item.code,
                StorageCode = item.storage_location.code,
                StorageName = item.storage_location.name,
                PlantCode = item.storage_location.plant.code,
                item.is_active
            })
            .ToListAsync();

        if (rows.Count == 0)
        {
            return new NotFoundObjectResult(Failure("No bins found for export."));
        }

        var lines = rows.Select(item =>
            $"BIN:{item.code} | STORAGE:{item.StorageCode} {item.StorageName} | PLANT:{item.PlantCode} | ACTIVE:{item.is_active}");

        var pdfBytes = BuildSimplePdf(
            "Bin QR Export",
            lines);

        return new FileContentResult(pdfBytes, "application/pdf")
        {
            FileDownloadName = $"bins-qr-{DateTime.UtcNow:yyyyMMddHHmmss}.pdf"
        };
    }
}
