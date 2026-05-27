using KB.SPMS.Service.Data;
using KB.SPMS.Service.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.Transfers;

public class UpdateTransferService : SpmsCommandServiceBase<UpdateTransferRequest>
{
    public UpdateTransferService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(UpdateTransferRequest request)
    {
        var transferNo = request.TransferNo?.Trim() ?? string.Empty;

        var transfer = await _db.storage_transfers
            .Include(item => item.storage_transfer_items)
            .FirstOrDefaultAsync(item => item.transfer_no == transferNo);

        if (transfer is null)
        {
            return new NotFoundObjectResult(Failure($"Transfer '{transferNo}' was not found."));
        }

        if (!string.Equals(transfer.status, "CREATED", StringComparison.OrdinalIgnoreCase))
        {
            return new ConflictObjectResult(Failure($"Transfer '{transferNo}' can only be edited in CREATED status."));
        }

        if (string.IsNullOrWhiteSpace(request.SourceStorageCode) ||
            string.IsNullOrWhiteSpace(request.TargetStorageCode))
        {
            return new BadRequestObjectResult(Failure("sourceStorageCode and targetStorageCode are required."));
        }

        if (request.Items.Count == 0)
        {
            return new BadRequestObjectResult(Failure("At least one transfer item is required."));
        }

        var sourceStorageCode = request.SourceStorageCode.Trim();
        var targetStorageCode = request.TargetStorageCode.Trim();

        var sourceStorage = await _db.storage_locations
            .AsNoTracking()
            .FirstOrDefaultAsync(location => location.code == sourceStorageCode);
        if (sourceStorage is null)
        {
            return new BadRequestObjectResult(Failure($"Source storage '{request.SourceStorageCode}' was not found."));
        }

        var targetStorage = await _db.storage_locations
            .AsNoTracking()
            .FirstOrDefaultAsync(location => location.code == targetStorageCode);
        if (targetStorage is null)
        {
            return new BadRequestObjectResult(Failure($"Target storage '{request.TargetStorageCode}' was not found."));
        }

        if (sourceStorage.id == targetStorage.id)
        {
            return new BadRequestObjectResult(Failure("sourceStorageCode and targetStorageCode cannot be the same."));
        }

        var materialCodes = request.Items
            .Select(item => item.MaterialCode?.Trim())
            .Where(code => !string.IsNullOrWhiteSpace(code))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        var materials = await _db.materials
            .AsNoTracking()
            .Where(item => materialCodes.Contains(item.code))
            .ToDictionaryAsync(item => item.code, StringComparer.OrdinalIgnoreCase);

        var binCodes = request.Items
            .Select(item => item.SourceBinCode?.Trim())
            .Concat(request.Items.Select(item => item.ExpectedTargetBinCode?.Trim()))
            .Where(code => !string.IsNullOrWhiteSpace(code))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        var bins = await _db.bins
            .AsNoTracking()
            .Where(item => binCodes.Contains(item.code))
            .ToDictionaryAsync(item => item.code, StringComparer.OrdinalIgnoreCase);

        transfer.origin_type = string.IsNullOrWhiteSpace(request.OriginType) ? "MANUAL" : request.OriginType.Trim().ToUpperInvariant();
        transfer.source_storage_location_id = sourceStorage.id;
        transfer.target_storage_location_id = targetStorage.id;
        transfer.remarks = request.Remarks?.Trim();
        transfer.updated_at = DateTime.UtcNow;

        if (transfer.origin_type is not ("GR" or "MR" or "MANUAL"))
        {
            return new BadRequestObjectResult(Failure("originType must be one of GR, MR, MANUAL."));
        }

        _db.storage_transfer_items.RemoveRange(transfer.storage_transfer_items);
        transfer.storage_transfer_items.Clear();

        var now = DateTime.UtcNow;
        var lineNo = 1;
        foreach (var item in request.Items)
        {
            if (item.TransferQty <= 0)
            {
                return new BadRequestObjectResult(Failure($"transferQty must be greater than 0 (line {lineNo})."));
            }

            if (string.IsNullOrWhiteSpace(item.MaterialCode))
            {
                return new BadRequestObjectResult(Failure($"materialCode is required (line {lineNo})."));
            }

            var materialCode = item.MaterialCode.Trim();
            if (!materials.TryGetValue(materialCode, out var material))
            {
                return new BadRequestObjectResult(Failure($"Material '{item.MaterialCode}' was not found (line {lineNo})."));
            }

            bin? sourceBin = null;
            if (!string.IsNullOrWhiteSpace(item.SourceBinCode))
            {
                var sourceBinCode = item.SourceBinCode.Trim();
                if (!bins.TryGetValue(sourceBinCode, out sourceBin))
                {
                    return new BadRequestObjectResult(Failure($"Source bin '{item.SourceBinCode}' was not found (line {lineNo})."));
                }

                if (sourceBin.storage_location_id != sourceStorage.id)
                {
                    return new BadRequestObjectResult(Failure(
                        $"Source bin '{item.SourceBinCode}' does not belong to source storage '{request.SourceStorageCode}' (line {lineNo})."));
                }
            }

            bin? expectedTargetBin = null;
            if (!string.IsNullOrWhiteSpace(item.ExpectedTargetBinCode))
            {
                var expectedTargetBinCode = item.ExpectedTargetBinCode.Trim();
                if (!bins.TryGetValue(expectedTargetBinCode, out expectedTargetBin))
                {
                    return new BadRequestObjectResult(Failure($"Expected target bin '{item.ExpectedTargetBinCode}' was not found (line {lineNo})."));
                }

                if (expectedTargetBin.storage_location_id != targetStorage.id)
                {
                    return new BadRequestObjectResult(Failure(
                        $"Expected target bin '{item.ExpectedTargetBinCode}' does not belong to target storage '{request.TargetStorageCode}' (line {lineNo})."));
                }
            }

            transfer.storage_transfer_items.Add(new storage_transfer_item
            {
                line_no = lineNo,
                material_id = material.id,
                material_code = material.code,
                short_name = item.ShortName?.Trim() ?? material.short_name,
                uom = item.Uom?.Trim() ?? material.uom,
                source_bin_id = sourceBin?.id,
                expected_target_bin_id = expectedTargetBin?.id,
                transfer_qty = item.TransferQty,
                created_at = now,
                updated_at = now
            });

            lineNo++;
        }

        await _db.SaveChangesAsync();

        return new OkObjectResult(Success(new
        {
            Id = transfer.id,
            TransferNo = transfer.transfer_no,
            Status = transfer.status,
            ItemCount = transfer.storage_transfer_items.Count
        }, "Transfer updated."));
    }
}
