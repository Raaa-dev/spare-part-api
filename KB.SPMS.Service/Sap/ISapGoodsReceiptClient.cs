namespace KB.SPMS.Service.Sap;

public interface ISapGoodsReceiptClient
{
    Task<SapGoodsReceiptPostResult> PostGoodsReceiptAsync(
        SapGoodsReceiptPostRequest request,
        CancellationToken cancellationToken = default);
}

public class SapGoodsReceiptPostRequest
{
    public string CorrelationId { get; set; } = string.Empty;

    public string IdempotencyKey { get; set; } = string.Empty;

    public string GrNo { get; set; } = string.Empty;

    public string? PoInboundNo { get; set; }

    public string? SupplierCode { get; set; }

    public string? SupplierName { get; set; }

    public DateOnly DocumentDate { get; set; }

    public DateOnly PostingDate { get; set; }

    public string? Remarks { get; set; }

    public string? PostedBy { get; set; }

    public IReadOnlyList<SapGoodsReceiptPostItem> Items { get; set; } = [];
}

public class SapGoodsReceiptPostItem
{
    public int LineNo { get; set; }

    public string MaterialCode { get; set; } = string.Empty;

    public decimal ReceivingQty { get; set; }

    public string? Uom { get; set; }
}

public class SapGoodsReceiptPostResult
{
    public SapCallOutcome Outcome { get; set; }

    public string? SapGrNo { get; set; }

    public string Message { get; set; } = string.Empty;

    public string? RawResponse { get; set; }
}
