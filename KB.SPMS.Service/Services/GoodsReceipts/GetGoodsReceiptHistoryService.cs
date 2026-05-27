using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.GoodsReceipts;

public class GetGoodsReceiptHistoryService : SpmsCommandServiceBase<GetGoodsReceiptHistoryRequest>
{
    public GetGoodsReceiptHistoryService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(GetGoodsReceiptHistoryRequest request)
    {
        var grNo = request.GrNo?.Trim() ?? string.Empty;

        var goodsReceipt = await _db.goods_receipts
            .AsNoTracking()
            .Where(item => item.gr_no == grNo)
            .Select(item => new
            {
                item.id,
                item.gr_no,
                item.status,
                item.created_at,
                item.posted_at,
                item.updated_at
            })
            .FirstOrDefaultAsync();

        if (goodsReceipt is null)
        {
            return new NotFoundObjectResult(Failure($"Goods receipt '{grNo}' was not found."));
        }

        var history = new List<HistoryPayload>
        {
            new(goodsReceipt.created_at, "CREATED", "SYSTEM", "Goods receipt document created.")
        };

        if (goodsReceipt.posted_at.HasValue)
        {
            history.Add(new HistoryPayload(goodsReceipt.posted_at.Value, "POSTED", "SYSTEM", "Goods receipt posted."));
        }

        var sapJobs = await _db.sap_sync_jobs
            .AsNoTracking()
            .Where(job => job.entity_id == goodsReceipt.id && EF.Functions.ILike(job.entity_type, "%goods%receipt%"))
            .OrderByDescending(job => job.created_at)
            .Select(job => new HistoryPayload(
                job.created_at,
                job.status,
                "SAP_SYNC",
                job.error_message ?? job.response_payload ?? "SAP sync job updated.",
                job.id,
                job.job_type,
                job.retry_count))
            .ToListAsync();

        history.AddRange(sapJobs);

        var ordered = history.OrderByDescending(item => item.Timestamp).ToList();

        return new OkObjectResult(Success(new
        {
            GrNo = goodsReceipt.gr_no,
            CurrentStatus = goodsReceipt.status,
            Timeline = ordered
        }));
    }

    private sealed record HistoryPayload(
        DateTime Timestamp,
        string Status,
        string Source,
        string Message,
        long? JobId = null,
        string? JobType = null,
        int? RetryCount = null);
}
