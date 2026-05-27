using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.MaterialRequisitions;

public class ConfirmMaterialRequisitionService : SpmsCommandServiceBase<ConfirmMaterialRequisitionRequest>
{
    public ConfirmMaterialRequisitionService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(ConfirmMaterialRequisitionRequest request)
    {
        var currentUserId = await ResolveCurrentUserIdAsync();
        if (!currentUserId.HasValue)
        {
            return new BadRequestObjectResult(Failure("Current user is not mapped in app_users."));
        }

        var mrNo = request.MrNo?.Trim() ?? string.Empty;
        var materialRequisition = await _db.material_requisitions
            .FirstOrDefaultAsync(item => item.mr_no == mrNo);

        if (materialRequisition is null)
        {
            return new NotFoundObjectResult(Failure($"Material requisition '{mrNo}' was not found."));
        }

        if (string.Equals(materialRequisition.status, "RECEIVED", StringComparison.OrdinalIgnoreCase))
        {
            return new OkObjectResult(Success(new
            {
                MrNo = materialRequisition.mr_no,
                materialRequisition.status,
                materialRequisition.received_at,
                materialRequisition.received_by_user_id
            }, "Material requisition already confirmed."));
        }

        if (!string.Equals(materialRequisition.status, "CREATED", StringComparison.OrdinalIgnoreCase))
        {
            return new ConflictObjectResult(Failure($"Material requisition '{mrNo}' must be in CREATED status to confirm."));
        }

        materialRequisition.status = "RECEIVED";
        materialRequisition.received_by_user_id = currentUserId.Value;
        materialRequisition.received_at = DateTime.UtcNow;
        materialRequisition.updated_at = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        return new OkObjectResult(Success(new
        {
            MrNo = materialRequisition.mr_no,
            materialRequisition.status,
            materialRequisition.received_at,
            materialRequisition.received_by_user_id
        }, "Material requisition confirmed."));
    }
}
