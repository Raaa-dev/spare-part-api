namespace KB.SPMS.Service.Sap;

public interface ISapTransferClient
{
    Task<SapTransferPostResult> PostTransferAsync(
        SapTransferPostRequest request,
        CancellationToken cancellationToken = default);
}

public class SapTransferPostRequest
{
    public string CorrelationId { get; set; } = string.Empty;

    public string IdempotencyKey { get; set; } = string.Empty;

    public string TransferNo { get; set; } = string.Empty;

    public string OriginType { get; set; } = string.Empty;

    public string SourceStorageCode { get; set; } = string.Empty;

    public string TargetStorageCode { get; set; } = string.Empty;

    public string? Remarks { get; set; }

    public string? PostedBy { get; set; }

    public IReadOnlyList<SapTransferPostItem> Items { get; set; } = [];
}

public class SapTransferPostItem
{
    public int LineNo { get; set; }

    public string MaterialCode { get; set; } = string.Empty;

    public decimal TransferQty { get; set; }

    public string? SourceBinCode { get; set; }

    public string? TargetBinCode { get; set; }
}

public class SapTransferPostResult
{
    public SapCallOutcome Outcome { get; set; }

    public string? SapTransferNo { get; set; }

    public string Message { get; set; } = string.Empty;

    public string? RawResponse { get; set; }
}
