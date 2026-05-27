using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.Transfers;

public class GetTransferByNoService : SpmsCommandServiceBase<GetTransferByNoRequest>
{
    public GetTransferByNoService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(GetTransferByNoRequest request)
    {
        var transferNo = request.TransferNo?.Trim() ?? string.Empty;

        var header = await _db.storage_transfers
            .AsNoTracking()
            .Where(transfer => transfer.transfer_no == transferNo)
            .Select(transfer => new
            {
                Id = transfer.id,
                TransferNo = transfer.transfer_no,
                OriginType = transfer.origin_type,
                SourceStorage = new
                {
                    Id = transfer.source_storage_location.id,
                    Code = transfer.source_storage_location.code,
                    Name = transfer.source_storage_location.name
                },
                TargetStorage = new
                {
                    Id = transfer.target_storage_location.id,
                    Code = transfer.target_storage_location.code,
                    Name = transfer.target_storage_location.name
                },
                Status = transfer.status,
                Remarks = transfer.remarks,
                SapTransferNo = transfer.sap_transfer_no,
                SapResponse = transfer.sap_response,
                CreatedByUserId = transfer.created_by_user_id,
                PostedByUserId = transfer.posted_by_user_id,
                CreatedAt = transfer.created_at,
                PostedAt = transfer.posted_at,
                UpdatedAt = transfer.updated_at
            })
            .FirstOrDefaultAsync();

        if (header is null)
        {
            return new NotFoundObjectResult(Failure($"Transfer '{transferNo}' was not found."));
        }

        var items = await _db.storage_transfer_items
            .AsNoTracking()
            .Where(item => item.storage_transfer.transfer_no == transferNo)
            .OrderBy(item => item.line_no)
            .Select(item => new
            {
                Id = item.id,
                LineNo = item.line_no,
                MaterialId = item.material_id,
                MaterialCode = item.material_code,
                ShortName = item.short_name,
                Uom = item.uom,
                TransferQty = item.transfer_qty,
                SourceBin = item.source_bin == null
                    ? null
                    : new { Id = item.source_bin.id, Code = item.source_bin.code },
                ExpectedTargetBin = item.expected_target_bin == null
                    ? null
                    : new { Id = item.expected_target_bin.id, Code = item.expected_target_bin.code },
                ScannedTargetBin = item.scanned_target_bin == null
                    ? null
                    : new { Id = item.scanned_target_bin.id, Code = item.scanned_target_bin.code },
                ScannedTargetBinCode = item.scanned_target_bin_code,
                IsBinMatch = item.is_bin_match,
                UpdatedAt = item.updated_at
            })
            .ToListAsync();

        return new OkObjectResult(Success(new
        {
            Header = header,
            Items = items
        }));
    }
}
