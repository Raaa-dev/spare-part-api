using System.Text;
using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.Transfers;

public class ExportTransfersService : SpmsCommandServiceBase<ExportTransfersRequest>
{
    public ExportTransfersService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(ExportTransfersRequest request)
    {
        var rows = await _db.storage_transfers
            .AsNoTracking()
            .OrderByDescending(item => item.created_at)
            .Select(item => new
            {
                item.transfer_no,
                item.origin_type,
                SourceStorageCode = item.source_storage_location.code,
                TargetStorageCode = item.target_storage_location.code,
                item.status,
                item.remarks,
                item.sap_transfer_no,
                item.created_at,
                item.posted_at,
                ItemCount = item.storage_transfer_items.Count,
                TotalTransferQty = item.storage_transfer_items.Select(x => (decimal?)x.transfer_qty).Sum() ?? 0m
            })
            .ToListAsync();

        var csv = BuildCsv(
            ["TransferNo", "OriginType", "SourceStorageCode", "TargetStorageCode", "Status", "Remarks", "SapTransferNo", "CreatedAtUtc", "PostedAtUtc", "ItemCount", "TotalTransferQty"],
            rows.Select(item => new string?[]
            {
                item.transfer_no,
                item.origin_type,
                item.SourceStorageCode,
                item.TargetStorageCode,
                item.status,
                item.remarks,
                item.sap_transfer_no,
                item.created_at.ToString("O"),
                item.posted_at?.ToString("O"),
                item.ItemCount.ToString(),
                item.TotalTransferQty.ToString("0.###")
            }));

        return new FileContentResult(
            Encoding.UTF8.GetBytes(csv),
            "application/octet-stream")
        {
            FileDownloadName = $"transfers-{DateTime.UtcNow:yyyyMMddHHmmss}.csv"
        };
    }
}
