namespace KB.SPMS.Service.Sap;

public interface ISapMaterialRequisitionClient
{
    Task<SapMaterialRequisitionPostResult> PostMaterialRequisitionAsync(
        SapMaterialRequisitionPostRequest request,
        CancellationToken cancellationToken = default);
}

public class SapMaterialRequisitionPostRequest
{
    public string CorrelationId { get; set; } = string.Empty;

    public string IdempotencyKey { get; set; } = string.Empty;

    public string MrNo { get; set; } = string.Empty;

    public string? Remarks { get; set; }

    public string? PostedBy { get; set; }
}

public class SapMaterialRequisitionPostResult
{
    public SapCallOutcome Outcome { get; set; }

    public string? SapGiNo { get; set; }

    public string Message { get; set; } = string.Empty;

    public string? RawResponse { get; set; }
}

public enum SapCallOutcome
{
    Success,
    BusinessError,
    Unknown
}
