namespace KB.SPMS.Service.StorageLocations;

public class ListStorageLocationsRequest
{
}

public class GetStorageLocationByCodeRequest
{
    public string StorageCode { get; set; } = string.Empty;
}

public class ListBinsByStorageCodeRequest
{
    public string StorageCode { get; set; } = string.Empty;
}
