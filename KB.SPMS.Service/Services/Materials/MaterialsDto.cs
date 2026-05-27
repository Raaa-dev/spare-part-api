namespace KB.SPMS.Service.Materials;

public class ListMaterialsRequest
{
    public int? Page { get; set; }

    public int? PageSize { get; set; }

    public string? Search { get; set; }
}

public class BulkUploadMaterialPicturesRequest
{
    public bool OverwriteExisting { get; set; }

    public List<BulkUploadMaterialPictureItem> Items { get; set; } = [];
}

public class BulkUploadMaterialPictureItem
{
    public string MaterialCode { get; set; } = string.Empty;

    public string ImageUrl { get; set; } = string.Empty;
}

public class GetMaterialPictureUploadResultRequest
{
    public long JobId { get; set; }
}

public class ExportMaterialQrRequest
{
    public List<string>? MaterialCodes { get; set; }

    public bool IncludeInactive { get; set; }
}

public class GetMaterialByCodeRequest
{
    public string MaterialCode { get; set; } = string.Empty;
}

public class UpdateMaterialPictureRequest
{
    public string MaterialCode { get; set; } = string.Empty;

    public string ImageUrl { get; set; } = string.Empty;
}

public class GetMaterialStockRequest
{
    public string MaterialCode { get; set; } = string.Empty;
}
