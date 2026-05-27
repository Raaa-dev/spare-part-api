using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.Transfers;

public class ListTransfersService : SpmsCommandServiceBase<ListTransfersRequest>
{
    public ListTransfersService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(ListTransfersRequest request)
    {
        var (safePage, safePageSize, skip) = NormalizePaging(request.Page, request.PageSize);
        var query = _db.storage_transfers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var pattern = BuildLikePattern(request.Search);
            query = query.Where(transfer =>
                EF.Functions.ILike(transfer.transfer_no, pattern)
                || EF.Functions.ILike(transfer.status, pattern)
                || (transfer.remarks != null && EF.Functions.ILike(transfer.remarks, pattern))
                || EF.Functions.ILike(transfer.source_storage_location.code, pattern)
                || EF.Functions.ILike(transfer.target_storage_location.code, pattern));
        }

        var total = await query.LongCountAsync();

        var rows = await query
            .OrderByDescending(transfer => transfer.created_at)
            .Skip(skip)
            .Take(safePageSize)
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
                CreatedByUserId = transfer.created_by_user_id,
                PostedByUserId = transfer.posted_by_user_id,
                CreatedAt = transfer.created_at,
                PostedAt = transfer.posted_at,
                ItemCount = transfer.storage_transfer_items.Count,
                TotalTransferQty = transfer.storage_transfer_items.Select(item => (decimal?)item.transfer_qty).Sum() ?? 0m
            })
            .ToListAsync();

        return new OkObjectResult(Paged(rows.Select(item => (object)item).ToList(), total, safePage, safePageSize));
    }
}
