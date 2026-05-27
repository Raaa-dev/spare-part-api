namespace KB.SPMS.Service.Transfers;

public class ListTransfersRequest
{
    public int? Page { get; set; }

    public int? PageSize { get; set; }

    public string? Search { get; set; }
}

public class CreateTransferRequest
{
    public string? OriginType { get; set; }

    public string SourceStorageCode { get; set; } = string.Empty;

    public string TargetStorageCode { get; set; } = string.Empty;

    public string? Remarks { get; set; }

    public List<TransferLineInput> Items { get; set; } = [];
}

public class TransferLineInput
{
    public string MaterialCode { get; set; } = string.Empty;

    public string? ShortName { get; set; }

    public string? Uom { get; set; }

    public string? SourceBinCode { get; set; }

    public string? ExpectedTargetBinCode { get; set; }

    public decimal TransferQty { get; set; }
}

public class ExportTransfersRequest
{
}

public class DeleteTransferRequest
{
    public string TransferNo { get; set; } = string.Empty;
}

public class GetTransferByNoRequest
{
    public string TransferNo { get; set; } = string.Empty;
}

public class UpdateTransferRequest
{
    public string TransferNo { get; set; } = string.Empty;

    public string? OriginType { get; set; }

    public string SourceStorageCode { get; set; } = string.Empty;

    public string TargetStorageCode { get; set; } = string.Empty;

    public string? Remarks { get; set; }

    public List<TransferLineInput> Items { get; set; } = [];
}

public class DeleteTransferItemRequest
{
    public string TransferNo { get; set; } = string.Empty;

    public int LineNo { get; set; }
}

public class ScanTransferTargetBinRequest
{
    public string TransferNo { get; set; } = string.Empty;

    public int LineNo { get; set; }

    public string ScannedBinCode { get; set; } = string.Empty;
}

public class PostTransferToSapRequest
{
    public string TransferNo { get; set; } = string.Empty;

    public string? IdempotencyKey { get; set; }

    public string? Remarks { get; set; }
}
