namespace KB.SPMS.Service.SapSync;

public class VerifyGoodsReceiptSapStatusRequest
{
    public string GrNo { get; set; } = string.Empty;
}

public class PullSapInventoryRequest
{
}

public class ListSapSyncJobsRequest
{
    public int? Page { get; set; }

    public int? PageSize { get; set; }
}

public class GetSapSyncJobByIdRequest
{
    public long JobId { get; set; }
}

public class RetrySapSyncJobRequest
{
    public long JobId { get; set; }
}

public class VerifyMaterialRequisitionSapStatusRequest
{
    public string MrNo { get; set; } = string.Empty;
}

public class PullSapMaterialsRequest
{
}

public class PullSapPurchaseOrdersRequest
{
}

public class PullSapStorageLocationsRequest
{
}

public class VerifyTransferSapStatusRequest
{
    public string TransferNo { get; set; } = string.Empty;
}

public class PullSapWorkOrdersRequest
{
}
