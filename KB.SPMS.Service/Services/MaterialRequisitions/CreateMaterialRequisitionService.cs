using KB.SPMS.Service.Data;
using KB.SPMS.Service.Data.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.MaterialRequisitions;

public class CreateMaterialRequisitionService : SpmsCommandServiceBase<CreateMaterialRequisitionRequest>
{
    public CreateMaterialRequisitionService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(CreateMaterialRequisitionRequest request)
    {
        var currentUserId = await ResolveCurrentUserIdAsync();
        if (!currentUserId.HasValue)
        {
            return new BadRequestObjectResult(Failure("Current user is not mapped in app_users."));
        }

        if (string.IsNullOrWhiteSpace(request.WorkOrderNo))
        {
            return new BadRequestObjectResult(Failure("workOrderNo is required."));
        }

        var workOrderNo = request.WorkOrderNo.Trim();
        var workOrder = await _db.work_orders
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.sap_work_order_no == workOrderNo);

        if (workOrder is null)
        {
            return new BadRequestObjectResult(Failure($"Work order '{request.WorkOrderNo}' was not found."));
        }

        var mrNo = await GenerateUniqueDocumentNoAsync("MR", candidate =>
            _db.material_requisitions.AsNoTracking().AnyAsync(materialRequisition => materialRequisition.mr_no == candidate));

        var items = request.Items ?? [];

        var materialCodes = items
            .Select(item => item.MaterialCode?.Trim())
            .Where(code => !string.IsNullOrWhiteSpace(code))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        var materials = await _db.materials
            .AsNoTracking()
            .Where(item => materialCodes.Contains(item.code))
            .ToDictionaryAsync(item => item.code, StringComparer.OrdinalIgnoreCase);

        var storageCodes = items
            .Select(item => item.SourceStorageCode?.Trim())
            .Where(code => !string.IsNullOrWhiteSpace(code))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        var storages = await _db.storage_locations
            .AsNoTracking()
            .Where(item => storageCodes.Contains(item.code))
            .ToDictionaryAsync(item => item.code, StringComparer.OrdinalIgnoreCase);

        var binCodes = items
            .Select(item => item.ExpectedBinCode?.Trim())
            .Where(code => !string.IsNullOrWhiteSpace(code))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        var bins = await _db.bins
            .AsNoTracking()
            .Where(item => binCodes.Contains(item.code))
            .ToDictionaryAsync(item => item.code, StringComparer.OrdinalIgnoreCase);

        var now = DateTime.UtcNow;
        var materialRequisition = new material_requisition
        {
            mr_no = mrNo,
            work_order_id = workOrder.id,
            status = "CREATED",
            equipment_desc = request.EquipmentDesc?.Trim(),
            cost_center_desc = request.CostCenterDesc?.Trim(),
            remarks = request.Remarks?.Trim(),
            created_by_user_id = currentUserId.Value,
            created_at = now,
            updated_at = now
        };

        var lineNo = 1;
        foreach (var item in items)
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

        _db.material_requisitions.Add(materialRequisition);
        await _db.SaveChangesAsync();

        return new ObjectResult(Success(new
        {
            Id = materialRequisition.id,
            MrNo = materialRequisition.mr_no,
            Status = materialRequisition.status,
            ItemCount = materialRequisition.material_requisition_items.Count
        }, "Material requisition created."))
        {
            StatusCode = StatusCodes.Status201Created
        };
    }
}
