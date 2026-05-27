using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.MaterialRequisitions;

public class GetMaterialRequisitionByNoService : SpmsCommandServiceBase<GetMaterialRequisitionByNoRequest>
{
    public GetMaterialRequisitionByNoService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(GetMaterialRequisitionByNoRequest request)
    {
        var mrNo = request.MrNo?.Trim() ?? string.Empty;

        var header = await _db.material_requisitions
            .AsNoTracking()
            .Where(materialRequisition => materialRequisition.mr_no == mrNo)
            .Select(materialRequisition => new
            {
                Id = materialRequisition.id,
                MrNo = materialRequisition.mr_no,
                WorkOrder = new
                {
                    Id = materialRequisition.work_order.id,
                    No = materialRequisition.work_order.sap_work_order_no,
                    Description = materialRequisition.work_order.description,
                    Status = materialRequisition.work_order.status
                },
                GiNo = materialRequisition.gi_no,
                Status = materialRequisition.status,
                EquipmentDesc = materialRequisition.equipment_desc,
                CostCenterDesc = materialRequisition.cost_center_desc,
                Remarks = materialRequisition.remarks,
                SapGiNo = materialRequisition.sap_gi_no,
                SapResponse = materialRequisition.sap_response,
                CreatedByUserId = materialRequisition.created_by_user_id,
                ReceivedByUserId = materialRequisition.received_by_user_id,
                PostedByUserId = materialRequisition.posted_by_user_id,
                CreatedAt = materialRequisition.created_at,
                ReceivedAt = materialRequisition.received_at,
                PostedAt = materialRequisition.posted_at,
                UpdatedAt = materialRequisition.updated_at
            })
            .FirstOrDefaultAsync();

        if (header is null)
        {
            return new NotFoundObjectResult(Failure($"Material requisition '{mrNo}' was not found."));
        }

        var items = await _db.material_requisition_items
            .AsNoTracking()
            .Where(item => item.material_requisition.mr_no == mrNo)
            .OrderBy(item => item.line_no)
            .Select(item => new
            {
                Id = item.id,
                LineNo = item.line_no,
                MaterialId = item.material_id,
                MaterialCode = item.material_code,
                ShortName = item.short_name,
                Uom = item.uom,
                ReqmntQty = item.reqmnt_qty,
                UsedQty = item.used_qty,
                SourceStorageLocation = item.source_storage_location == null
                    ? null
                    : new
                    {
                        Id = item.source_storage_location.id,
                        Code = item.source_storage_location.code,
                        Name = item.source_storage_location.name
                    },
                ExpectedBin = item.expected_bin == null
                    ? null
                    : new { Id = item.expected_bin.id, Code = item.expected_bin.code },
                ScannedBin = item.scanned_bin == null
                    ? null
                    : new { Id = item.scanned_bin.id, Code = item.scanned_bin.code },
                ScannedBinCode = item.scanned_bin_code,
                IsBinMatch = item.is_bin_match,
                UpdatedAt = item.updated_at
            })
            .ToListAsync();

        return new OkObjectResult(Success(new
        {
            Header = header,
            Items = items
        }));
    }
}
