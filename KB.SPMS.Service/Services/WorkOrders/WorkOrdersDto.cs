namespace KB.SPMS.Service.WorkOrders;

public class ListWorkOrdersRequest
{
    public int? Page { get; set; }

    public int? PageSize { get; set; }

    public string? Search { get; set; }
}

public class GetWorkOrderByNoRequest
{
    public string WorkOrderNo { get; set; } = string.Empty;
}

public class ListWorkOrderItemsRequest
{
    public string WorkOrderNo { get; set; } = string.Empty;
}

public class ListWorkOrderMaterialRequisitionsRequest
{
    public string WorkOrderNo { get; set; } = string.Empty;
}

public class GetWorkOrderQrRequest
{
    public string WorkOrderNo { get; set; } = string.Empty;
}
