namespace KB.SPMS.Service.MaterialRequisitions.Post;

public interface IMaterialRequisitionWriteRepository
{
    Task<MaterialRequisitionRecord?> GetByMrNoAsync(string mrNo, CancellationToken cancellationToken = default);

    Task<SapSyncJobRecord?> GetLatestJobByIdempotencyAsync(
        string mrNo,
        string idempotencyKey,
        CancellationToken cancellationToken = default);

    Task<long> CreateProcessingJobAsync(
        long materialRequisitionId,
        string requestPayloadJson,
        CancellationToken cancellationToken = default);

    Task MarkJobFailedAsync(
        long sapSyncJobId,
        string errorMessage,
        string? responsePayloadJson,
        CancellationToken cancellationToken = default);

    Task MarkJobPendingVerifyAsync(
        long sapSyncJobId,
        string message,
        string? responsePayloadJson,
        CancellationToken cancellationToken = default);

    Task FinalizeSuccessAsync(
        long materialRequisitionId,
        long sapSyncJobId,
        string sapGiNo,
        long? postedByUserId,
        string? materialRequisitionSapResponseJson,
        string? sapSyncResponsePayloadJson,
        CancellationToken cancellationToken = default);

    Task<long?> TryGetUserIdByExternalUserIdAsync(
        string? externalUserId,
        CancellationToken cancellationToken = default);
}

public class MaterialRequisitionRecord
{
    public long Id { get; set; }

    public string MrNo { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public string? GiNo { get; set; }
}

public class SapSyncJobRecord
{
    public long Id { get; set; }

    public string Status { get; set; } = string.Empty;

    public string? ResponsePayloadJson { get; set; }

    public string? ErrorMessage { get; set; }
}
