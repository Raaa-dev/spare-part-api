namespace KB.SPMS.API.Controllers.v1;

public class BinValidateRequest
{
    public string MaterialCode { get; set; } = string.Empty;

    public string ExpectedBinCode { get; set; } = string.Empty;

    public string ScannedBinCode { get; set; } = string.Empty;
}

public class GoodsReceiptUpsertRequest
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

    public List<GoodsReceiptItemInput> Items { get; set; } = [];
}

public class GoodsReceiptItemInput
{
    public string MaterialCode { get; set; } = string.Empty;

    public string? ShortName { get; set; }

    public string? Uom { get; set; }

    public decimal? OrderQty { get; set; }

    public decimal ReceivingQty { get; set; }
}

public class GoodsReceiptPostRequest
{
    public string? IdempotencyKey { get; set; }

    public string? Remarks { get; set; }
}

public class MaterialRequisitionUpsertRequest
{
    public string WorkOrderNo { get; set; } = string.Empty;

    public string? EquipmentDesc { get; set; }

    public string? CostCenterDesc { get; set; }

    public string? Remarks { get; set; }

    public List<MaterialRequisitionItemInput>? Items { get; set; }
}

public class MaterialRequisitionItemInput
{
    public string? MaterialCode { get; set; }

    public string? ShortName { get; set; }

    public string? Uom { get; set; }

    public decimal ReqmntQty { get; set; }

    public decimal? UsedQty { get; set; }

    public string? SourceStorageCode { get; set; }

    public string? ExpectedBinCode { get; set; }
}

public class MrScanItemRequest
{
    public string BinCode { get; set; } = string.Empty;

    public string MaterialCode { get; set; } = string.Empty;

    public decimal ReqmntQty { get; set; }
}

public class UsedQtyRequest
{
    public decimal UsedQty { get; set; }
}

public class MaterialPictureUpdateRequest
{
    public string ImageUrl { get; set; } = string.Empty;
}

public class TransferUpsertRequest
{
    public string? OriginType { get; set; }

    public string SourceStorageCode { get; set; } = string.Empty;

    public string TargetStorageCode { get; set; } = string.Empty;

    public string? Remarks { get; set; }

    public List<TransferItemInput> Items { get; set; } = [];
}

public class TransferItemInput
{
    public string MaterialCode { get; set; } = string.Empty;

    public string? ShortName { get; set; }

    public string? Uom { get; set; }

    public string? SourceBinCode { get; set; }

    public string? ExpectedTargetBinCode { get; set; }

    public decimal TransferQty { get; set; }
}

public class TransferScanTargetBinRequest
{
    public string ScannedBinCode { get; set; } = string.Empty;
}

public class TransferPostRequest
{
    public string? IdempotencyKey { get; set; }

    public string? Remarks { get; set; }
}

public class UserUpsertRequestBody
{
    public string ExternalUserId { get; set; } = string.Empty;

    public string Username { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public string? Email { get; set; }

    public long? SupervisorUserId { get; set; }

    public List<string> Roles { get; set; } = [];
}

public class UserStatusRequestBody
{
    public bool IsActive { get; set; }
}

public class UserRolesRequestBody
{
    public List<string> Roles { get; set; } = [];
}

public class UserSupervisorRequestBody
{
    public long? SupervisorUserId { get; set; }
}

public class BinQrExportRequest
{
    public List<string>? BinCodes { get; set; }

    public bool IncludeInactive { get; set; }
}

public class MaterialQrExportRequest
{
    public List<string>? MaterialCodes { get; set; }

    public bool IncludeInactive { get; set; }
}

public class MaterialPictureBulkUploadRequest
{
    public bool OverwriteExisting { get; set; }

    public List<MaterialPictureBulkUploadItem> Items { get; set; } = [];
}

public class MaterialPictureBulkUploadItem
{
    public string MaterialCode { get; set; } = string.Empty;

    public string ImageUrl { get; set; } = string.Empty;
}
