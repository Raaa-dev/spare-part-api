using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.MaterialRequisitions;

public class DeleteMaterialRequisitionService : SpmsCommandServiceBase<DeleteMaterialRequisitionRequest>
{
    public DeleteMaterialRequisitionService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(DeleteMaterialRequisitionRequest request)
    {
        var mrNo = request.MrNo?.Trim() ?? string.Empty;

        var materialRequisition = await _db.material_requisitions
            .FirstOrDefaultAsync(item => item.mr_no == mrNo);

        if (materialRequisition is null)
        {
            return new NotFoundObjectResult(Failure($"Material requisition '{mrNo}' was not found."));
        }

        if (!string.Equals(materialRequisition.status, "CREATED", StringComparison.OrdinalIgnoreCase))
        {
            return new ConflictObjectResult(Failure($"Material requisition '{mrNo}' can only be deleted in CREATED status."));
        }

        _db.material_requisitions.Remove(materialRequisition);
        await _db.SaveChangesAsync();

        return new OkObjectResult(Success(new { MrNo = mrNo }, "Material requisition deleted."));
    }
}
