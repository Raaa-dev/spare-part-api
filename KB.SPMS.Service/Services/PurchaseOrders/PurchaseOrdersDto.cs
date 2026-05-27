namespace KB.SPMS.Service.PurchaseOrders;

public class ListPurchaseOrdersRequest
{
    public int? Page { get; set; }

    public int? PageSize { get; set; }

    public string? Search { get; set; }
}

public class ListPendingPurchaseOrdersRequest
{
}

public class GetPurchaseOrderByNoRequest
{
    public string PoNo { get; set; } = string.Empty;
}

public class ListPurchaseOrderItemsRequest
{
    public string PoNo { get; set; } = string.Empty;
}
