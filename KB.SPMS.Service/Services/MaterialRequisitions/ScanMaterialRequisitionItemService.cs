using KB.SPMS.Service.Data;
using KB.SPMS.Service.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.MaterialRequisitions;

public class ScanMaterialRequisitionItemService : SpmsCommandServiceBase<ScanMaterialRequisitionItemRequest>
{
    public ScanMaterialRequisitionItemService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(ScanMaterialRequisitionItemRequest request)
    {
        var mrNo = request.MrNo?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(request.BinCode) ||
            string.IsNullOrWhiteSpace(request.MaterialCode) ||
            request.ReqmntQty <= 0)
        {
            return new BadRequestObjectResult(Failure("binCode, materialCode, and reqmntQty (> 0) are required."));
        }

        var materialRequisition = await _db.material_requisitions
            .Include(item => item.material_requisition_items)
            .FirstOrDefaultAsync(item => item.mr_no == mrNo);

        if (materialRequisition is null)
        {
            return new NotFoundObjectResult(Failure($"Material requisition '{mrNo}' was not found."));
        }

        if (!string.Equals(materialRequisition.status, "CREATED", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(materialRequisition.status, "RECEIVED", StringComparison.OrdinalIgnoreCase))
        {
            return new ConflictObjectResult(Failure($"Material requisition '{mrNo}' is not in a scannable status."));
        }

        var materialCode = request.MaterialCode.Trim();
        var material = await _db.materials
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.code == materialCode);

        if (material is null)
        {
            return new BadRequestObjectResult(Failure($"Material '{request.MaterialCode}' was not found."));
        }

        var binCode = request.BinCode.Trim();
        var scannedBin = await _db.bins
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.code == binCode);

        if (scannedBin is null)
        {
            return new BadRequestObjectResult(Failure($"Bin '{request.BinCode}' was not found."));
        }

        var expectedBin = await _db.material_default_bins
            .AsNoTracking()
            .Where(item => item.material_id == material.id)
            .OrderByDescending(item => item.is_primary)
            .Select(item => item.bin)
            .FirstOrDefaultAsync();

        var lineNo = materialRequisition.material_requisition_items.Count == 0
            ? 1
            : materialRequisition.material_requisition_items.Max(item => item.line_no) + 1;

        var itemLine = new material_requisition_item
        {
            material_requisition_id = materialRequisition.id,
            line_no = lineNo,
            material_id = material.id,
            material_code = material.code,
            short_name = material.short_name,
            uom = material.uom,
            reqmnt_qty = request.ReqmntQty,
            used_qty = 0m,
            source_storage_location_id = scannedBin.storage_location_id,
            expected_bin_id = expectedBin?.id,
            scanned_bin_id = scannedBin.id,
            scanned_bin_code = scannedBin.code,
            is_bin_match = expectedBin is null
                ? null
                : string.Equals(expectedBin.code, scannedBin.code, StringComparison.OrdinalIgnoreCase),
            created_at = DateTime.UtcNow,
            updated_at = DateTime.UtcNow
        };

        materialRequisition.material_requisition_items.Add(itemLine);
        materialRequisition.updated_at = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return new OkObjectResult(Success(new
        {
            MrNo = materialRequisition.mr_no,
            itemLine.line_no,
            itemLine.material_code,
            itemLine.reqmnt_qty,
            itemLine.scanned_bin_code,
            itemLine.is_bin_match
        }, "Material requisition item scanned and added."));
    }
}
