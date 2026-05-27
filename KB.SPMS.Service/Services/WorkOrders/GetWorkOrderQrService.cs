using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.WorkOrders;

public class GetWorkOrderQrService : SpmsCommandServiceBase<GetWorkOrderQrRequest>
{
    public GetWorkOrderQrService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(GetWorkOrderQrRequest request)
    {
        var exists = await _db.work_orders
            .AsNoTracking()
            .AnyAsync(workOrder => workOrder.sap_work_order_no == request.WorkOrderNo);

        if (!exists)
        {
            return new NotFoundObjectResult(Failure($"Work order '{request.WorkOrderNo}' was not found."));
        }

        return new OkObjectResult(Success(new
        {
            WorkOrderNo = request.WorkOrderNo,
            QrContent = $"WO:{request.WorkOrderNo}"
        }));
    }
}
