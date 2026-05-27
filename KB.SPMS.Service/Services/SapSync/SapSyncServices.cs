using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.SapSync;

public class VerifyGoodsReceiptSapStatusService : SpmsCommandServiceBase<VerifyGoodsReceiptSapStatusRequest>
{
    public VerifyGoodsReceiptSapStatusService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider) { }

    protected override async Task<ActionResult> ExecuteAsync(VerifyGoodsReceiptSapStatusRequest request)
    {
        var entityId = await _db.goods_receipts
            .AsNoTracking()
            .Where(gr => gr.gr_no == request.GrNo)
            .Select(gr => (long?)gr.id)
            .FirstOrDefaultAsync();

        if (!entityId.HasValue)
        {
            return new NotFoundObjectResult(Failure($"Goods receipt '{request.GrNo}' was not found."));
        }

        var job = await EnqueueSapSyncJobAsync("VERIFY_GOODS_RECEIPT", "PUSH", "GOODS_RECEIPT", entityId, $"{{\"grNo\":\"{request.GrNo}\"}}");

        return new ObjectResult(Success(new { JobId = job.id, job.status, job.created_at }, "SAP verification job queued."))
        {
            StatusCode = StatusCodes.Status202Accepted
        };
    }
}

public class PullSapInventoryService : SpmsCommandServiceBase<PullSapInventoryRequest>
{
    public PullSapInventoryService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider) { }

    protected override async Task<ActionResult> ExecuteAsync(PullSapInventoryRequest request)
    {
        var job = await EnqueueSapSyncJobAsync("PULL_INVENTORY", "PULL", "INVENTORY", null, null);
        return new ObjectResult(Success(new { JobId = job.id, job.status, job.created_at }, "SAP inventory pull job queued."))
        {
            StatusCode = StatusCodes.Status202Accepted
        };
    }
}

public class ListSapSyncJobsService : SpmsCommandServiceBase<ListSapSyncJobsRequest>
{
    public ListSapSyncJobsService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider) { }

    protected override async Task<ActionResult> ExecuteAsync(ListSapSyncJobsRequest request)
    {
        var (safePage, safePageSize, skip) = NormalizePaging(request.Page, request.PageSize);

        var query = _db.sap_sync_jobs.AsNoTracking();
        var total = await query.LongCountAsync();

        var rows = await query
            .OrderByDescending(job => job.created_at)
            .Skip(skip)
            .Take(safePageSize)
            .Select(job => new
            {
                Id = job.id,
                JobType = job.job_type,
                Direction = job.direction,
                EntityType = job.entity_type,
                EntityId = job.entity_id,
                Status = job.status,
                RetryCount = job.retry_count,
                NextRetryAt = job.next_retry_at,
                ErrorMessage = job.error_message,
                CreatedAt = job.created_at,
                UpdatedAt = job.updated_at
            })
            .ToListAsync();

        return new OkObjectResult(Paged(rows.Select(item => (object)item).ToList(), total, safePage, safePageSize));
    }
}

public class GetSapSyncJobByIdService : SpmsCommandServiceBase<GetSapSyncJobByIdRequest>
{
    public GetSapSyncJobByIdService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider) { }

    protected override async Task<ActionResult> ExecuteAsync(GetSapSyncJobByIdRequest request)
    {
        var row = await _db.sap_sync_jobs
            .AsNoTracking()
            .Where(job => job.id == request.JobId)
            .Select(job => new
            {
                Id = job.id,
                JobType = job.job_type,
                Direction = job.direction,
                EntityType = job.entity_type,
                EntityId = job.entity_id,
                Status = job.status,
                RequestPayload = job.request_payload,
                ResponsePayload = job.response_payload,
                ErrorMessage = job.error_message,
                RetryCount = job.retry_count,
                NextRetryAt = job.next_retry_at,
                CreatedAt = job.created_at,
                UpdatedAt = job.updated_at
            })
            .FirstOrDefaultAsync();

        if (row is null)
        {
            return new NotFoundObjectResult(Failure($"SAP sync job '{request.JobId}' was not found."));
        }

        return new OkObjectResult(Success(row));
    }
}

public class RetrySapSyncJobService : SpmsCommandServiceBase<RetrySapSyncJobRequest>
{
    public RetrySapSyncJobService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider) { }

    protected override async Task<ActionResult> ExecuteAsync(RetrySapSyncJobRequest request)
    {
        var row = await _db.sap_sync_jobs
            .FirstOrDefaultAsync(job => job.id == request.JobId);

        if (row is null)
        {
            return new NotFoundObjectResult(Failure($"SAP sync job '{request.JobId}' was not found."));
        }

        row.status = "PENDING";
        row.error_message = null;
        row.next_retry_at = null;
        row.retry_count += 1;
        row.updated_at = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        return new OkObjectResult(Success(new
        {
            Id = row.id,
            Status = row.status,
            RetryCount = row.retry_count,
            UpdatedAt = row.updated_at
        }, "SAP sync job queued for retry."));
    }
}

public class VerifyMaterialRequisitionSapStatusService : SpmsCommandServiceBase<VerifyMaterialRequisitionSapStatusRequest>
{
    public VerifyMaterialRequisitionSapStatusService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider) { }

    protected override async Task<ActionResult> ExecuteAsync(VerifyMaterialRequisitionSapStatusRequest request)
    {
        var entityId = await _db.material_requisitions
            .AsNoTracking()
            .Where(mr => mr.mr_no == request.MrNo)
            .Select(mr => (long?)mr.id)
            .FirstOrDefaultAsync();

        if (!entityId.HasValue)
        {
            return new NotFoundObjectResult(Failure($"Material requisition '{request.MrNo}' was not found."));
        }

        var job = await EnqueueSapSyncJobAsync("VERIFY_MATERIAL_REQUISITION", "PUSH", "MATERIAL_REQUISITION", entityId, $"{{\"mrNo\":\"{request.MrNo}\"}}");

        return new ObjectResult(Success(new { JobId = job.id, job.status, job.created_at }, "SAP verification job queued."))
        {
            StatusCode = StatusCodes.Status202Accepted
        };
    }
}

public class PullSapMaterialsService : SpmsCommandServiceBase<PullSapMaterialsRequest>
{
    public PullSapMaterialsService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider) { }

    protected override async Task<ActionResult> ExecuteAsync(PullSapMaterialsRequest request)
    {
        var job = await EnqueueSapSyncJobAsync("PULL_MATERIALS", "PULL", "MATERIAL", null, null);
        return new ObjectResult(Success(new { JobId = job.id, job.status, job.created_at }, "SAP material pull job queued."))
        {
            StatusCode = StatusCodes.Status202Accepted
        };
    }
}

public class PullSapPurchaseOrdersService : SpmsCommandServiceBase<PullSapPurchaseOrdersRequest>
{
    public PullSapPurchaseOrdersService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider) { }

    protected override async Task<ActionResult> ExecuteAsync(PullSapPurchaseOrdersRequest request)
    {
        var job = await EnqueueSapSyncJobAsync("PULL_PURCHASE_ORDERS", "PULL", "PURCHASE_ORDER", null, null);
        return new ObjectResult(Success(new { JobId = job.id, job.status, job.created_at }, "SAP purchase order pull job queued."))
        {
            StatusCode = StatusCodes.Status202Accepted
        };
    }
}

public class PullSapStorageLocationsService : SpmsCommandServiceBase<PullSapStorageLocationsRequest>
{
    public PullSapStorageLocationsService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider) { }

    protected override async Task<ActionResult> ExecuteAsync(PullSapStorageLocationsRequest request)
    {
        var job = await EnqueueSapSyncJobAsync("PULL_STORAGE_LOCATIONS", "PULL", "STORAGE_LOCATION", null, null);
        return new ObjectResult(Success(new { JobId = job.id, job.status, job.created_at }, "SAP storage location pull job queued."))
        {
            StatusCode = StatusCodes.Status202Accepted
        };
    }
}

public class VerifyTransferSapStatusService : SpmsCommandServiceBase<VerifyTransferSapStatusRequest>
{
    public VerifyTransferSapStatusService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider) { }

    protected override async Task<ActionResult> ExecuteAsync(VerifyTransferSapStatusRequest request)
    {
        var entityId = await _db.storage_transfers
            .AsNoTracking()
            .Where(transfer => transfer.transfer_no == request.TransferNo)
            .Select(transfer => (long?)transfer.id)
            .FirstOrDefaultAsync();

        if (!entityId.HasValue)
        {
            return new NotFoundObjectResult(Failure($"Transfer '{request.TransferNo}' was not found."));
        }

        var job = await EnqueueSapSyncJobAsync("VERIFY_TRANSFER", "PUSH", "TRANSFER", entityId, $"{{\"transferNo\":\"{request.TransferNo}\"}}");

        return new ObjectResult(Success(new { JobId = job.id, job.status, job.created_at }, "SAP verification job queued."))
        {
            StatusCode = StatusCodes.Status202Accepted
        };
    }
}

public class PullSapWorkOrdersService : SpmsCommandServiceBase<PullSapWorkOrdersRequest>
{
    public PullSapWorkOrdersService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider) { }

    protected override async Task<ActionResult> ExecuteAsync(PullSapWorkOrdersRequest request)
    {
        var job = await EnqueueSapSyncJobAsync("PULL_WORK_ORDERS", "PULL", "WORK_ORDER", null, null);
        return new ObjectResult(Success(new { JobId = job.id, job.status, job.created_at }, "SAP work order pull job queued."))
        {
            StatusCode = StatusCodes.Status202Accepted
        };
    }
}
