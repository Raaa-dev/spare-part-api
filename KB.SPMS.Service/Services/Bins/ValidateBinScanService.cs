using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.Bins;

public class ValidateBinScanService : SpmsCommandServiceBase<ValidateBinScanRequest>
{
    public ValidateBinScanService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(ValidateBinScanRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.MaterialCode) ||
            string.IsNullOrWhiteSpace(request.ExpectedBinCode) ||
            string.IsNullOrWhiteSpace(request.ScannedBinCode))
        {
            return new BadRequestObjectResult(Failure("materialCode, expectedBinCode, and scannedBinCode are required."));
        }

        var materialCode = request.MaterialCode.Trim();
        var expectedBinCode = request.ExpectedBinCode.Trim();
        var scannedBinCode = request.ScannedBinCode.Trim();

        var material = await _db.materials
            .AsNoTracking()
            .Where(item => item.code == materialCode)
            .Select(item => new { item.id, item.code, item.short_name })
            .FirstOrDefaultAsync();

        if (material is null)
        {
            return new NotFoundObjectResult(Failure($"Material '{materialCode}' was not found."));
        }

        var expectedBin = await _db.bins
            .AsNoTracking()
            .Where(bin => bin.code == expectedBinCode)
            .Select(bin => new { bin.id, bin.code, StorageCode = bin.storage_location.code })
            .FirstOrDefaultAsync();

        if (expectedBin is null)
        {
            return new NotFoundObjectResult(Failure($"Expected bin '{expectedBinCode}' was not found."));
        }

        var scannedBin = await _db.bins
            .AsNoTracking()
            .Where(bin => bin.code == scannedBinCode)
            .Select(bin => new { bin.id, bin.code, StorageCode = bin.storage_location.code })
            .FirstOrDefaultAsync();

        if (scannedBin is null)
        {
            return new NotFoundObjectResult(Failure($"Scanned bin '{scannedBinCode}' was not found."));
        }

        var isExpectedForMaterial = await _db.material_default_bins
            .AsNoTracking()
            .AnyAsync(map => map.material_id == material.id && map.bin_id == expectedBin.id);

        var isMatch = string.Equals(expectedBin.code, scannedBin.code, StringComparison.OrdinalIgnoreCase);

        return new OkObjectResult(Success(new
        {
            MaterialCode = material.code,
            MaterialName = material.short_name,
            ExpectedBin = expectedBin,
            ScannedBin = scannedBin,
            IsExpectedForMaterial = isExpectedForMaterial,
            IsMatch = isMatch
        }));
    }
}
