namespace KB.SPMS.Service.MaterialRequisitions;

public class ListMaterialRequisitionsRequest
{
    public int? Page { get; set; }

    public int? PageSize { get; set; }

    public string? Search { get; set; }
}

public class CreateMaterialRequisitionRequest
{
    public string WorkOrderNo { get; set; } = string.Empty;

    public string? EquipmentDesc { get; set; }

    public string? CostCenterDesc { get; set; }

    public string? Remarks { get; set; }

    public List<MaterialRequisitionLineInput>? Items { get; set; }
}

public class MaterialRequisitionLineInput
{
    public string? MaterialCode { get; set; }

    public string? ShortName { get; set; }

    public string? Uom { get; set; }

    public decimal ReqmntQty { get; set; }

    public decimal? UsedQty { get; set; }

    public string? SourceStorageCode { get; set; }

    public string? ExpectedBinCode { get; set; }
}

public class ExportMaterialRequisitionsRequest
{
}

public class DeleteMaterialRequisitionRequest
{
    public string MrNo { get; set; } = string.Empty;
}

public class GetMaterialRequisitionByNoRequest
{
    public string MrNo { get; set; } = string.Empty;
}

public class UpdateMaterialRequisitionRequest
{
    public string MrNo { get; set; } = string.Empty;

    public string? WorkOrderNo { get; set; }

    public string? EquipmentDesc { get; set; }

    public string? CostCenterDesc { get; set; }

    public string? Remarks { get; set; }

    public List<MaterialRequisitionLineInput>? Items { get; set; }
}

public class ConfirmMaterialRequisitionRequest
{
    public string MrNo { get; set; } = string.Empty;
}

public class ScanMaterialRequisitionItemRequest
{
    public string MrNo { get; set; } = string.Empty;

    public string BinCode { get; set; } = string.Empty;

    public string MaterialCode { get; set; } = string.Empty;

    public decimal ReqmntQty { get; set; }
}

public class UpdateMaterialRequisitionUsedQtyRequest
{
    public string MrNo { get; set; } = string.Empty;

    public int LineNo { get; set; }

    public decimal UsedQty { get; set; }
}
