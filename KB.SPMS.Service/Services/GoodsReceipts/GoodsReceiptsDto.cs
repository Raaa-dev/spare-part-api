namespace KB.SPMS.Service.GoodsReceipts;

public class ListGoodsReceiptsRequest
{
    public int? Page { get; set; }

    public int? PageSize { get; set; }

    public string? Search { get; set; }
}

public class CreateGoodsReceiptRequest
{
    public string PoInboundNo { get; set; } = string.Empty;

    public string? PurchaseOrderNo { get; set; }

    public string? SupplierCode { get; set; }

    public string? SupplierName { get; set; }

    public string GrTempStorageCode { get; set; } = string.Empty;

    public string? DeliveryNote { get; set; }

    public string? HeaderText { get; set; }

    public string? BillOfLading { get; set; }

    public DateOnly? DocumentDate { get; set; }

    public DateOnly? PostingDate { get; set; }

    public string? Remarks { get; set; }

    public List<GoodsReceiptLineInput> Items { get; set; } = [];
}

public class GoodsReceiptLineInput
{
    public string MaterialCode { get; set; } = string.Empty;

    public string? ShortName { get; set; }

    public string? Uom { get; set; }

    public decimal? OrderQty { get; set; }

    public decimal ReceivingQty { get; set; }
}

public class ExportGoodsReceiptsRequest
{
}

public class GetGoodsReceiptByNoRequest
{
    public string GrNo { get; set; } = string.Empty;
}

public class UpdateGoodsReceiptRequest
{
    public string GrNo { get; set; } = string.Empty;

    public string PoInboundNo { get; set; } = string.Empty;

    public string? PurchaseOrderNo { get; set; }

    public string? SupplierCode { get; set; }

    public string? SupplierName { get; set; }

    public string GrTempStorageCode { get; set; } = string.Empty;

    public string? DeliveryNote { get; set; }

    public string? HeaderText { get; set; }

    public string? BillOfLading { get; set; }

    public DateOnly? DocumentDate { get; set; }

    public DateOnly? PostingDate { get; set; }

    public string? Remarks { get; set; }

    public List<GoodsReceiptLineInput> Items { get; set; } = [];
}

public class GetGoodsReceiptHistoryRequest
{
    public string GrNo { get; set; } = string.Empty;
}

public class PostGoodsReceiptToSapRequest
{
    public string GrNo { get; set; } = string.Empty;

    public string? IdempotencyKey { get; set; }

    public string? Remarks { get; set; }
}
