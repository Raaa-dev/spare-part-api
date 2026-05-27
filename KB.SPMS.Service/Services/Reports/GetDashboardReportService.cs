using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.Reports;

public class GetDashboardReportService : SpmsCommandServiceBase<GetDashboardReportRequest>
{
    public GetDashboardReportService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(GetDashboardReportRequest request)
    {
        var currentUserId = await ResolveCurrentUserIdAsync();

        var materialCount = await _db.materials.AsNoTracking().LongCountAsync();
        var materialActiveCount = await _db.materials.AsNoTracking().LongCountAsync(x => x.is_active);
        var workOrderOpenCount = await _db.work_orders.AsNoTracking().LongCountAsync(x => x.status != "CLOSED");
        var purchaseOrderPendingCount = await _db.purchase_orders.AsNoTracking().LongCountAsync(x => x.status != "CLOSED" && x.status != "COMPLETED" && x.status != "CANCELLED");
        var goodsReceiptCreatedCount = await _db.goods_receipts.AsNoTracking().LongCountAsync(x => x.status == "CREATED");
        var transferCreatedCount = await _db.storage_transfers.AsNoTracking().LongCountAsync(x => x.status == "CREATED");
        var requisitionCreatedCount = await _db.material_requisitions.AsNoTracking().LongCountAsync(x => x.status == "CREATED");
        var totalInventoryQty = await _db.inventory_balances.AsNoTracking().Select(x => (decimal?)x.quantity).SumAsync() ?? 0m;

        long unreadNotifications = 0;
        if (currentUserId.HasValue)
        {
            unreadNotifications = await _db.notifications
                .AsNoTracking()
                .LongCountAsync(x => x.user_id == currentUserId.Value && !x.is_read);
        }

        var data = new
        {
            Materials = new { Total = materialCount, Active = materialActiveCount },
            WorkOrders = new { Open = workOrderOpenCount },
            PurchaseOrders = new { Pending = purchaseOrderPendingCount },
            GoodsReceipts = new { Created = goodsReceiptCreatedCount },
            Transfers = new { Created = transferCreatedCount },
            MaterialRequisitions = new { Created = requisitionCreatedCount },
            Inventory = new { TotalQuantity = totalInventoryQty },
            Notifications = new { Unread = unreadNotifications }
        };

        return new OkObjectResult(Success(data));
    }
}
