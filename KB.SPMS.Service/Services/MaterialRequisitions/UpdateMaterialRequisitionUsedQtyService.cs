using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.MaterialRequisitions;

public class UpdateMaterialRequisitionUsedQtyService : SpmsCommandServiceBase<UpdateMaterialRequisitionUsedQtyRequest>
{
    public UpdateMaterialRequisitionUsedQtyService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(UpdateMaterialRequisitionUsedQtyRequest request)
    {
        var mrNo = request.MrNo?.Trim() ?? string.Empty;

        if (request.UsedQty < 0)
        {
            return new BadRequestObjectResult(Failure("usedQty must be greater than or equal to 0."));
        }

        var itemLine = await _db.material_requisition_items
            .Include(item => item.material_requisition)
            .FirstOrDefaultAsync(item =>
                item.material_requisition.mr_no == mrNo &&
                item.line_no == request.LineNo);

        if (itemLine is null)
        {
            return new NotFoundObjectResult(Failure($"Material requisition line '{mrNo}/{request.LineNo}' was not found."));
        }

        if (request.UsedQty > itemLine.reqmnt_qty)
        {
            return new BadRequestObjectResult(Failure($"usedQty cannot exceed reqmntQty ({itemLine.reqmnt_qty})."));
        }

        itemLine.used_qty = request.UsedQty;
        itemLine.updated_at = DateTime.UtcNow;
        itemLine.material_requisition.updated_at = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        return new OkObjectResult(Success(new
        {
            MrNo = mrNo,
            LineNo = request.LineNo,
            itemLine.reqmnt_qty,
            itemLine.used_qty
        }, "Used quantity updated."));
    }
}
