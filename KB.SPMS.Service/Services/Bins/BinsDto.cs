namespace KB.SPMS.Service.Bins;

public class ExportBinQrRequest
{
    public List<string>? BinCodes { get; set; }

    public bool IncludeInactive { get; set; }
}

public class ValidateBinScanRequest
{
    public string MaterialCode { get; set; } = string.Empty;

    public string ExpectedBinCode { get; set; } = string.Empty;

    public string ScannedBinCode { get; set; } = string.Empty;
}

public class GetBinByCodeRequest
{
    public string BinCode { get; set; } = string.Empty;
}
