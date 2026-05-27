using KB.SPMS.Service.Data;
using KB.SPMS.Service.Data.Entities;
using KB.SPMS.Service.Sap;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.GoodsReceipts;

public class PostGoodsReceiptToSapService : SpmsCommandServiceBase<PostGoodsReceiptToSapRequest>
{
    private readonly ISapGoodsReceiptClient _sapGoodsReceiptClient;

    public PostGoodsReceiptToSapService(
        SpmsDbContext db,
        ISapGoodsReceiptClient sapGoodsReceiptClient,
        IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
        _sapGoodsReceiptClient = sapGoodsReceiptClient;
    }

    protected override async Task<ActionResult> ExecuteAsync(PostGoodsReceiptToSapRequest request)
    {
        var grNo = request.GrNo?.Trim() ?? string.Empty;
        var idempotencyKey = request.IdempotencyKey?.Trim();

        if (string.IsNullOrWhiteSpace(idempotencyKey))
        {
            return new BadRequestObjectResult(Failure("X-Idempotency-Key header (or idempotencyKey body) is required."));
        }

        var currentUserId = await ResolveCurrentUserIdAsync();
        var goodsReceipt = await _db.goods_receipts
            .Include(row => row.goods_receipt_items)
            .FirstOrDefaultAsync(row => row.gr_no == grNo);

        if (goodsReceipt is null)
        {
            return new NotFoundObjectResult(Failure($"Goods receipt '{grNo}' was not found."));
        }

        if (string.Equals(goodsReceipt.status, "POSTED", StringComparison.OrdinalIgnoreCase))
        {
            return new OkObjectResult(Success(new
            {
                GrNo = goodsReceipt.gr_no,
                DocumentStatus = goodsReceipt.status,
                SapGrNo = goodsReceipt.sap_gr_no,
                SyncStatus = "POSTED",
                IdempotencyState = "REPLAY"
            }, "Goods receipt already posted."));
        }

        if (!string.Equals(goodsReceipt.status, "CREATED", StringComparison.OrdinalIgnoreCase))
        {
            return new ConflictObjectResult(Failure($"Goods receipt '{grNo}' must be in CREATED status before posting."));
        }

        var existingJob = await _db.sap_sync_jobs
            .AsNoTracking()
            .Where(job =>
                job.job_type == "GR_POST_DIRECT"
                && job.entity_type == "GOODS_RECEIPT"
                && job.entity_id == goodsReceipt.id
                && job.request_payload != null
                && EF.Functions.ILike(job.request_payload, $"%\\\"idempotencyKey\\\":\\\"{idempotencyKey}\\\"%"))
            .OrderByDescending(job => job.id)
            .FirstOrDefaultAsync();

        if (existingJob is not null)
        {
            if (string.Equals(existingJob.status, "SUCCESS", StringComparison.OrdinalIgnoreCase))
            {
                return new OkObjectResult(Success(new
                {
                    GrNo = goodsReceipt.gr_no,
                    DocumentStatus = "POSTED",
                    SapGrNo = goodsReceipt.sap_gr_no,
                    JobId = existingJob.id,
                    JobStatus = existingJob.status,
                    SyncStatus = "POSTED",
                    IdempotencyState = "REPLAY"
                }, "Idempotent replay."));
            }

            if (IsPendingSapJobStatus(existingJob.status))
            {
                return new ObjectResult(Success(new
                {
                    GrNo = goodsReceipt.gr_no,
                    DocumentStatus = goodsReceipt.status,
                    JobId = existingJob.id,
                    JobStatus = existingJob.status,
                    SyncStatus = "PENDING_VERIFY",
                    IdempotencyState = "REPLAY"
                }, "A request with this idempotency key is already queued."))
                {
                    StatusCode = StatusCodes.Status202Accepted
                };
            }

            return new ConflictObjectResult(Failure(existingJob.error_message ?? "Previous request with the same idempotency key failed."));
        }

        if (goodsReceipt.goods_receipt_items.Count == 0)
        {
            return new ConflictObjectResult(Failure($"Goods receipt '{grNo}' has no item lines to post."));
        }

        if (goodsReceipt.goods_receipt_items.Any(item =>
                !item.material_id.HasValue ||
                string.IsNullOrWhiteSpace(item.material_code)))
        {
            return new ConflictObjectResult(Failure(
                $"Goods receipt '{grNo}' has item rows missing material mapping. Please edit and save before posting."));
        }

        var requestPayload = SerializeJson(new
        {
            grNo = goodsReceipt.gr_no,
            idempotencyKey,
            remarks = request.Remarks,
            postedByUserId = currentUserId,
            requestedAtUtc = DateTime.UtcNow
        });

        var correlationId = Guid.NewGuid().ToString("N");

        var job = await EnqueueSapSyncJobAsync(
            "GR_POST_DIRECT",
            "PUSH",
            "GOODS_RECEIPT",
            goodsReceipt.id,
            requestPayload,
            status: "PROCESSING");

        var sapRequest = new SapGoodsReceiptPostRequest
        {
            CorrelationId = correlationId,
            IdempotencyKey = idempotencyKey,
            GrNo = goodsReceipt.gr_no,
            PoInboundNo = goodsReceipt.po_inbound_no,
            SupplierCode = goodsReceipt.supplier_code,
            SupplierName = goodsReceipt.supplier_name,
            DocumentDate = goodsReceipt.document_date,
            PostingDate = goodsReceipt.posting_date,
            Remarks = request.Remarks ?? goodsReceipt.remarks,
            PostedBy = ResolveDisplayName(),
            Items = goodsReceipt.goods_receipt_items
                .OrderBy(item => item.line_no)
                .Select(item => new SapGoodsReceiptPostItem
                {
                    LineNo = item.line_no,
                    MaterialCode = item.material_code ?? string.Empty,
                    ReceivingQty = item.receiving_qty,
                    Uom = item.uom
                })
                .ToList()
        };

        var sapResult = await _sapGoodsReceiptClient.PostGoodsReceiptAsync(sapRequest);

        if (sapResult.Outcome == SapCallOutcome.Success)
        {
            var sapGrNo = string.IsNullOrWhiteSpace(sapResult.SapGrNo)
                ? $"UNKNOWN-GR-{DateTimeOffset.UtcNow:yyyyMMddHHmmss}"
                : sapResult.SapGrNo.Trim();

            var now = DateTime.UtcNow;
            var sapResponseJson = NormalizeJsonPayload(sapResult.RawResponse);

            await using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                foreach (var item in goodsReceipt.goods_receipt_items)
                {
                    if (!item.material_id.HasValue)
                    {
                        throw new InvalidOperationException($"Material mapping is missing at GR item line {item.line_no}.");
                    }

                    await ApplyInventoryDeltaAsync(
                        item.material_id.Value,
                        goodsReceipt.gr_temp_storage_location_id,
                        null,
                        item.receiving_qty,
                        now);

                    _db.inventory_movements.Add(new inventory_movement
                    {
                        movement_type = "GR_POST",
                        reference_type = "GOODS_RECEIPT",
                        reference_id = goodsReceipt.id,
                        material_id = item.material_id.Value,
                        from_storage_location_id = null,
                        from_bin_id = null,
                        to_storage_location_id = goodsReceipt.gr_temp_storage_location_id,
                        to_bin_id = null,
                        quantity = item.receiving_qty,
                        movement_at = now,
                        performed_by_user_id = currentUserId,
                        note = $"GR {goodsReceipt.gr_no} posted."
                    });
                }

                goodsReceipt.status = "POSTED";
                goodsReceipt.sap_gr_no = sapGrNo;
                goodsReceipt.sap_response = sapResponseJson;
                goodsReceipt.posted_by_user_id = currentUserId;
                goodsReceipt.posted_at = now;
                goodsReceipt.updated_at = now;

                job.status = "SUCCESS";
                job.error_message = null;
                job.response_payload = SerializeJson(new
                {
                    goodsReceipt.gr_no,
                    sapGrNo,
                    correlationId,
                    syncStatus = "POSTED"
                });
                job.updated_at = now;
                job.next_retry_at = null;

                await _db.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _db.ChangeTracker.Clear();
                await UpdateSapSyncJobStateAsync(job.id, "FAILED", ex.Message, sapResult.RawResponse);
                return new ConflictObjectResult(Failure(ex.Message));
            }

            return new OkObjectResult(Success(new
            {
                GrNo = goodsReceipt.gr_no,
                DocumentStatus = "POSTED",
                SapGrNo = sapGrNo,
                CorrelationId = correlationId,
                SyncStatus = "POSTED",
                IdempotencyState = "NEW"
            }, sapResult.Message));
        }

        if (sapResult.Outcome == SapCallOutcome.BusinessError)
        {
            await UpdateSapSyncJobStateAsync(job.id, "FAILED", sapResult.Message, sapResult.RawResponse);
            return new BadRequestObjectResult(Failure(sapResult.Message));
        }

        await UpdateSapSyncJobStateAsync(
            job.id,
            "RETRY",
            sapResult.Message,
            sapResult.RawResponse,
            incrementRetry: true,
            nextRetryAtUtc: DateTime.UtcNow.AddMinutes(2));

        return new ObjectResult(Success(new
        {
            GrNo = goodsReceipt.gr_no,
            DocumentStatus = goodsReceipt.status,
            JobId = job.id,
            JobStatus = "RETRY",
            SyncStatus = "PENDING_VERIFY",
            IdempotencyState = "NEW"
        }, "SAP result is pending verification."))
        {
            StatusCode = StatusCodes.Status202Accepted
        };
    }
}
