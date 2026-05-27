using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.Transfers;

public class DeleteTransferService : SpmsCommandServiceBase<DeleteTransferRequest>
{
    public DeleteTransferService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(DeleteTransferRequest request)
    {
        var transferNo = request.TransferNo?.Trim() ?? string.Empty;

        var transfer = await _db.storage_transfers
            .FirstOrDefaultAsync(item => item.transfer_no == transferNo);

        if (transfer is null)
        {
            return new NotFoundObjectResult(Failure($"Transfer '{transferNo}' was not found."));
        }

        if (!string.Equals(transfer.status, "CREATED", StringComparison.OrdinalIgnoreCase))
        {
            return new ConflictObjectResult(Failure($"Transfer '{transferNo}' can only be deleted in CREATED status."));
        }

        _db.storage_transfers.Remove(transfer);
        await _db.SaveChangesAsync();

        return new OkObjectResult(Success(new { TransferNo = transferNo }, "Transfer deleted."));
    }
}
