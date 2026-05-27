using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.Transfers;

public class DeleteTransferItemService : SpmsCommandServiceBase<DeleteTransferItemRequest>
{
    public DeleteTransferItemService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(DeleteTransferItemRequest request)
    {
        var transferNo = request.TransferNo?.Trim() ?? string.Empty;

        var transfer = await _db.storage_transfers
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.transfer_no == transferNo);

        if (transfer is null)
        {
            return new NotFoundObjectResult(Failure($"Transfer '{transferNo}' was not found."));
        }

        if (!string.Equals(transfer.status, "CREATED", StringComparison.OrdinalIgnoreCase))
        {
            return new ConflictObjectResult(Failure($"Transfer '{transferNo}' can only be edited in CREATED status."));
        }

        var itemLine = await _db.storage_transfer_items
            .FirstOrDefaultAsync(item =>
                item.storage_transfer_id == transfer.id &&
                item.line_no == request.LineNo);

        if (itemLine is null)
        {
            return new NotFoundObjectResult(Failure($"Transfer item '{transferNo}/{request.LineNo}' was not found."));
        }

        _db.storage_transfer_items.Remove(itemLine);
        await _db.SaveChangesAsync();

        return new OkObjectResult(Success(new
        {
            TransferNo = transferNo,
            LineNo = request.LineNo
        }, "Transfer item deleted."));
    }
}
