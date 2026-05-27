namespace KB.SPMS.Service.Sap;

public sealed class SapWriteThroughOptions
{
    public const string SectionName = "SapWriteThrough";

    public string? BaseUrl { get; set; }

    public string MaterialRequisitionPostPath { get; set; } = "/material-requisitions/post";

    public string GoodsReceiptPostPath { get; set; } = "/goods-receipts/post";

    public string TransferPostPath { get; set; } = "/transfers/post";

    public int TimeoutSeconds { get; set; } = 20;

    public string? ApiKeyHeaderName { get; set; }

    public string? ApiKey { get; set; }

    public bool UseMockWhenUnconfigured { get; set; } = false;

    public bool AllowInvalidHttpsCertificate { get; set; } = false;
}
