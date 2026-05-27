using KB.SPMS.Service.Data;
using KB.SPMS.Service.Data.Entities;
using KB.SPMS.Service.Sap;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.Transfers;

public class PostTransferToSapService : SpmsCommandServiceBase<PostTransferToSapRequest>
{
    private readonly ISapTransferClient _sapTransferClient;

    public PostTransferToSapService(
        SpmsDbContext db,
        ISapTransferClient sapTransferClient,
        IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
        _sapTransferClient = sapTransferClient;
    }

    protected override async Task<ActionResult> ExecuteAsync(PostTransferToSapRequest request)
    {
        var transferNo = request.TransferNo?.Trim() ?? string.Empty;
        var idempotencyKey = request.IdempotencyKey?.Trim();

        if (string.IsNullOrWhiteSpace(idempotencyKey))
        {
            return new BadRequestObjectResult(Failure("X-Idempotency-Key header (or idempotencyKey body) is required."));
        }

        var currentUserId = await ResolveCurrentUserIdAsync();
        var transfer = await _db.storage_transfers
            .Include(item => item.storage_transfer_items)
            .FirstOrDefaultAsync(item => item.transfer_no == transferNo);

        if (transfer is null)
        {
            return new NotFoundObjectResult(Failure($"Transfer '{transferNo}' was not found."));
        }

        if (string.Equals(transfer.status, "POSTED", StringComparison.OrdinalIgnoreCase))
        {
            return new OkObjectResult(Success(new
            {
                TransferNo = transfer.transfer_no,
                DocumentStatus = transfer.status,
                SapTransferNo = transfer.sap_transfer_no,
                SyncStatus = "POSTED",
                IdempotencyState = "REPLAY"
            }, "Transfer already posted."));
        }

        if (!string.Equals(transfer.status, "CREATED", StringComparison.OrdinalIgnoreCase))
        {
            return new ConflictObjectResult(Failure($"Transfer '{transferNo}' must be in CREATED status before posting."));
        }

        if (transfer.storage_transfer_items.Count == 0)
        {
            return new ConflictObjectResult(Failure($"Transfer '{transferNo}' has no item lines to post."));
        }

        var existingJob = await _db.sap_sync_jobs
            .AsNoTracking()
            .Where(job =>
                job.job_type == "TRANSFER_POST_DIRECT"
                && job.entity_type == "TRANSFER"
                && job.entity_id == transfer.id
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
                    TransferNo = transfer.transfer_no,
                    DocumentStatus = "POSTED",
                    SapTransferNo = transfer.sap_transfer_no,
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
                    TransferNo = transfer.transfer_no,
                    DocumentStatus = transfer.status,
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

        if (transfer.storage_transfer_items.Any(item =>
                !item.material_id.HasValue ||
                string.IsNullOrWhiteSpace(item.material_code)))
        {
            return new ConflictObjectResult(Failure(
                $"Transfer '{transferNo}' has item rows missing material mapping. Please edit and save before posting."));
        }

        var requestPayload = SerializeJson(new
        {
            transferNo = transfer.transfer_no,
            idempotencyKey,
            remarks = request.Remarks,
            postedByUserId = currentUserId,
            requestedAtUtc = DateTime.UtcNow
        });

        var correlationId = Guid.NewGuid().ToString("N");

        var job = await EnqueueSapSyncJobAsync(
            "TRANSFER_POST_DIRECT",
            "PUSH",
            "TRANSFER",
            transfer.id,
            requestPayload,
            status: "PROCESSING");

        var storageCodes = await _db.storage_locations
            .AsNoTracking()
            .Where(location =>
                location.id == transfer.source_storage_location_id ||
                location.id == transfer.target_storage_location_id)
            .ToDictionaryAsync(location => location.id, location => location.code);

        if (!storageCodes.TryGetValue(transfer.source_storage_location_id, out var sourceStorageCode) ||
            !storageCodes.TryGetValue(transfer.target_storage_location_id, out var targetStorageCode))
        {
            await UpdateSapSyncJobStateAsync(job.id, "FAILED", "Transfer storage location is invalid.", null);
            return new ConflictObjectResult(Failure("Transfer storage location is invalid."));
        }

        var relatedBinIds = transfer.storage_transfer_items
            .SelectMany(item => new[] { item.source_bin_id, item.expected_target_bin_id, item.scanned_target_bin_id })
            .Where(id => id.HasValue)
            .Select(id => id!.Value)
            .Distinct()
            .ToArray();

        var binCodes = await _db.bins
            .AsNoTracking()
            .Where(bin => relatedBinIds.Contains(bin.id))
            .ToDictionaryAsync(bin => bin.id, bin => bin.code);

        var sapRequest = new SapTransferPostRequest
        {
            CorrelationId = correlationId,
            IdempotencyKey = idempotencyKey,
            TransferNo = transfer.transfer_no,
            OriginType = transfer.origin_type,
            SourceStorageCode = sourceStorageCode,
            TargetStorageCode = targetStorageCode,
            Remarks = request.Remarks ?? transfer.remarks,
            PostedBy = ResolveDisplayName(),
            Items = transfer.storage_transfer_items
                .OrderBy(item => item.line_no)
                .Select(item => new SapTransferPostItem
                {
                    LineNo = item.line_no,
                    MaterialCode = item.material_code ?? string.Empty,
                    TransferQty = item.transfer_qty,
                    SourceBinCode = item.source_bin_id.HasValue && binCodes.TryGetValue(item.source_bin_id.Value, out var sourceBinCode)
                        ? sourceBinCode
                        : null,
                    TargetBinCode = item.scanned_target_bin_id.HasValue && binCodes.TryGetValue(item.scanned_target_bin_id.Value, out var scannedTargetBinCode)
                        ? scannedTargetBinCode
                        : item.expected_target_bin_id.HasValue && binCodes.TryGetValue(item.expected_target_bin_id.Value, out var expectedTargetBinCode)
                            ? expectedTargetBinCode
                            : null
                })
                .ToList()
        };

        var sapResult = await _sapTransferClient.PostTransferAsync(sapRequest);

        if (sapResult.Outcome == SapCallOutcome.Success)
        {
            var sapTransferNo = string.IsNullOrWhiteSpace(sapResult.SapTransferNo)
                ? $"UNKNOWN-TR-{DateTimeOffset.UtcNow:yyyyMMddHHmmss}"
                : sapResult.SapTransferNo.Trim();

            var now = DateTime.UtcNow;
            var sapResponseJson = NormalizeJsonPayload(sapResult.RawResponse);

            await using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                foreach (var item in transfer.storage_transfer_items)
                {
                    if (!item.material_id.HasValue)
                    {
                        throw new InvalidOperationException($"Material mapping is missing at transfer item line {item.line_no}.");
                    }

                    var targetBinId = item.scanned_target_bin_id ?? item.expected_target_bin_id;

                    await ApplyInventoryDeltaAsync(
                        item.material_id.Value,
                        transfer.source_storage_location_id,
                        item.source_bin_id,
                        -item.transfer_qty,
                        now);

                    await ApplyInventoryDeltaAsync(
                        item.material_id.Value,
                        transfer.target_storage_location_id,
                        targetBinId,
                        item.transfer_qty,
                        now);

                    _db.inventory_movements.Add(new inventory_movement
                    {
                        movement_type = "TRANSFER_POST",
                        reference_type = "TRANSFER",
                        reference_id = transfer.id,
                        material_id = item.material_id.Value,
                        from_storage_location_id = transfer.source_storage_location_id,
                        from_bin_id = item.source_bin_id,
                        to_storage_location_id = transfer.target_storage_location_id,
                        to_bin_id = targetBinId,
                        quantity = item.transfer_qty,
                        movement_at = now,
                        performed_by_user_id = currentUserId,
                        note = $"Transfer {transfer.transfer_no} posted."
                    });
                }

                transfer.status = "POSTED";
                transfer.sap_transfer_no = sapTransferNo;
                transfer.sap_response = sapResponseJson;
                transfer.posted_by_user_id = currentUserId;
                transfer.posted_at = now;
                transfer.updated_at = now;

                job.status = "SUCCESS";
                job.error_message = null;
                job.response_payload = SerializeJson(new
                {
                    transfer.transfer_no,
                    sapTransferNo,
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
                TransferNo = transfer.transfer_no,
                DocumentStatus = "POSTED",
                SapTransferNo = sapTransferNo,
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
            TransferNo = transfer.transfer_no,
            DocumentStatus = transfer.status,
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
