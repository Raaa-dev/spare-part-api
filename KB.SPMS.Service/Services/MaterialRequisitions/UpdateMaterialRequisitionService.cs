using KB.SPMS.Service.Data;
using KB.SPMS.Service.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.MaterialRequisitions;

public class UpdateMaterialRequisitionService : SpmsCommandServiceBase<UpdateMaterialRequisitionRequest>
{
    public UpdateMaterialRequisitionService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(UpdateMaterialRequisitionRequest request)
    {
        var mrNo = request.MrNo?.Trim() ?? string.Empty;

        var materialRequisition = await _db.material_requisitions
            .Include(item => item.material_requisition_items)
            .Include(item => item.work_order)
            .FirstOrDefaultAsync(item => item.mr_no == mrNo);

        if (materialRequisition is null)
        {
            return new NotFoundObjectResult(Failure($"Material requisition '{mrNo}' was not found."));
        }

        if (!string.Equals(materialRequisition.status, "CREATED", StringComparison.OrdinalIgnoreCase))
        {
            return new ConflictObjectResult(Failure($"Material requisition '{mrNo}' can only be edited in CREATED status."));
        }

        if (!string.IsNullOrWhiteSpace(request.WorkOrderNo) &&
            !string.Equals(request.WorkOrderNo.Trim(), materialRequisition.work_order.sap_work_order_no, StringComparison.OrdinalIgnoreCase))
        {
            var workOrderNo = request.WorkOrderNo.Trim();
            var workOrderId = await _db.work_orders
                .AsNoTracking()
                .Where(item => item.sap_work_order_no == workOrderNo)
                .Select(item => (long?)item.id)
                .FirstOrDefaultAsync();

            if (!workOrderId.HasValue)
            {
                return new BadRequestObjectResult(Failure($"Work order '{request.WorkOrderNo}' was not found."));
            }

            materialRequisition.work_order_id = workOrderId.Value;
        }

        materialRequisition.equipment_desc = request.EquipmentDesc?.Trim();
        materialRequisition.cost_center_desc = request.CostCenterDesc?.Trim();
        materialRequisition.remarks = request.Remarks?.Trim();
        materialRequisition.updated_at = DateTime.UtcNow;

        if (request.Items is not null)
        {
            var materialCodes = request.Items
                .Select(item => item.MaterialCode?.Trim())
                .Where(code => !string.IsNullOrWhiteSpace(code))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            var materials = await _db.materials
                .AsNoTracking()
                .Where(item => materialCodes.Contains(item.code))
                .ToDictionaryAsync(item => item.code, StringComparer.OrdinalIgnoreCase);

            var storageCodes = request.Items
                .Select(item => item.SourceStorageCode?.Trim())
                .Where(code => !string.IsNullOrWhiteSpace(code))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            var storages = await _db.storage_locations
                .AsNoTracking()
                .Where(item => storageCodes.Contains(item.code))
                .ToDictionaryAsync(item => item.code, StringComparer.OrdinalIgnoreCase);

            var binCodes = request.Items
                .Select(item => item.ExpectedBinCode?.Trim())
                .Where(code => !string.IsNullOrWhiteSpace(code))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            var bins = await _db.bins
                .AsNoTracking()
                .Where(item => binCodes.Contains(item.code))
                .ToDictionaryAsync(item => item.code, StringComparer.OrdinalIgnoreCase);

            _db.material_requisition_items.RemoveRange(materialRequisition.material_requisition_items);
            materialRequisition.material_requisition_items.Clear();

            var now = DateTime.UtcNow;
            var lineNo = 1;
            foreach (var item in request.Items)
            {
                if (item.ReqmntQty <= 0)
                {
                    return new BadRequestObjectResult(Failure($"reqmntQty must be greater than 0 (line {lineNo})."));
                }

                material? material = null;
                if (!string.IsNullOrWhiteSpace(item.MaterialCode))
                {
                    var materialCode = item.MaterialCode.Trim();
                    if (!materials.TryGetValue(materialCode, out material))
                    {
                        return new BadRequestObjectResult(Failure($"Material '{item.MaterialCode}' was not found (line {lineNo})."));
                    }
                }

                storage_location? sourceStorage = null;
                if (!string.IsNullOrWhiteSpace(item.SourceStorageCode))
                {
                    var sourceStorageCode = item.SourceStorageCode.Trim();
                    if (!storages.TryGetValue(sourceStorageCode, out sourceStorage))
                    {
                        return new BadRequestObjectResult(Failure($"Source storage '{item.SourceStorageCode}' was not found (line {lineNo})."));
                    }
                }

                bin? expectedBin = null;
                if (!string.IsNullOrWhiteSpace(item.ExpectedBinCode))
                {
                    var expectedBinCode = item.ExpectedBinCode.Trim();
                    if (!bins.TryGetValue(expectedBinCode, out expectedBin))
                    {
                        return new BadRequestObjectResult(Failure($"Expected bin '{item.ExpectedBinCode}' was not found (line {lineNo})."));
                    }

                    if (sourceStorage is null)
                    {
                        sourceStorage = await _db.storage_locations
                            .AsNoTracking()
                            .FirstOrDefaultAsync(location => location.id == expectedBin.storage_location_id);
                    }
                    else if (sourceStorage.id != expectedBin.storage_location_id)
                    {
                        return new BadRequestObjectResult(Failure(
                            $"Expected bin '{item.ExpectedBinCode}' does not belong to source storage '{item.SourceStorageCode}' (line {lineNo})."));
                    }
                }

                materialRequisition.material_requisition_items.Add(new material_requisition_item
                {
                    line_no = lineNo,
                    material_id = material?.id,
                    material_code = item.MaterialCode?.Trim() ?? material?.code,
                    short_name = item.ShortName?.Trim() ?? material?.short_name,
                    uom = item.Uom?.Trim() ?? material?.uom,
                    reqmnt_qty = item.ReqmntQty,
                    used_qty = item.UsedQty,
                    source_storage_location_id = sourceStorage?.id,
                    expected_bin_id = expectedBin?.id,
                    scanned_bin_id = null,
                    scanned_bin_code = null,
                    is_bin_match = null,
                    created_at = now,
                    updated_at = now
                });

                lineNo++;
            }
        }

        await _db.SaveChangesAsync();

        return new OkObjectResult(Success(new
        {
            Id = materialRequisition.id,
            MrNo = materialRequisition.mr_no,
            Status = materialRequisition.status,
            ItemCount = materialRequisition.material_requisition_items.Count
        }, "Material requisition updated."));
    }
}
