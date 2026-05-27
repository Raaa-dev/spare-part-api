namespace KB.SPMS.Service.Inventory;

public class GetInventoryByMaterialCodeRequest
{
    public string MaterialCode { get; set; } = string.Empty;
}

public class ListInventoryMovementsRequest
{
    public int? Page { get; set; }

    public int? PageSize { get; set; }
}

public class GetInventoryStorageLocationsRequest
{
}

public class ListInventoryByStorageCodeRequest
{
    public string StorageCode { get; set; } = string.Empty;
}
