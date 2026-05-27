using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.Transfers;

public class ScanTransferTargetBinService : SpmsCommandServiceBase<ScanTransferTargetBinRequest>
{
    public ScanTransferTargetBinService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(ScanTransferTargetBinRequest request)
    {
        var transferNo = request.TransferNo?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(request.ScannedBinCode))
        {
            return new BadRequestObjectResult(Failure("scannedBinCode is required."));
        }

        var transfer = await _db.storage_transfers
            .FirstOrDefaultAsync(item => item.transfer_no == transferNo);

        if (transfer is null)
        {
            return new NotFoundObjectResult(Failure($"Transfer '{transferNo}' was not found."));
        }

        if (!string.Equals(transfer.status, "CREATED", StringComparison.OrdinalIgnoreCase))
        {
            return new ConflictObjectResult(Failure($"Transfer '{transferNo}' is not in scannable status."));
        }

        var itemLine = await _db.storage_transfer_items
            .FirstOrDefaultAsync(item =>
                item.storage_transfer_id == transfer.id &&
                item.line_no == request.LineNo);

        if (itemLine is null)
        {
            return new NotFoundObjectResult(Failure($"Transfer item '{transferNo}/{request.LineNo}' was not found."));
        }

        var scannedBinCode = request.ScannedBinCode.Trim();
        var scannedBin = await _db.bins
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.code == scannedBinCode);

        if (scannedBin is null)
        {
            return new BadRequestObjectResult(Failure($"Scanned bin '{request.ScannedBinCode}' was not found."));
        }

        if (scannedBin.storage_location_id != transfer.target_storage_location_id)
        {
            return new BadRequestObjectResult(Failure(
                $"Scanned bin '{request.ScannedBinCode}' does not belong to target storage for transfer '{transferNo}'."));
        }

        itemLine.scanned_target_bin_id = scannedBin.id;
        itemLine.scanned_target_bin_code = scannedBin.code;
        itemLine.is_bin_match = itemLine.expected_target_bin_id.HasValue
            ? itemLine.expected_target_bin_id == scannedBin.id
            : null;
        itemLine.updated_at = DateTime.UtcNow;
        transfer.updated_at = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        return new OkObjectResult(Success(new
        {
            TransferNo = transferNo,
            LineNo = request.LineNo,
            ScannedBinCode = itemLine.scanned_target_bin_code,
            itemLine.is_bin_match
        }, "Target bin scan recorded."));
    }
}
