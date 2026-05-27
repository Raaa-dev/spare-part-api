using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.Notifications;

public class MarkAllNotificationsReadService : SpmsCommandServiceBase<MarkAllNotificationsReadRequest>
{
    public MarkAllNotificationsReadService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(MarkAllNotificationsReadRequest request)
    {
        var currentUserId = await ResolveCurrentUserIdAsync();
        if (!currentUserId.HasValue)
        {
            return new NotFoundObjectResult(Failure("Current user is not mapped in app_users."));
        }

        var unreadRows = await _db.notifications
            .Where(notification => notification.user_id == currentUserId.Value && !notification.is_read)
            .ToListAsync();

        if (unreadRows.Count == 0)
        {
            return new OkObjectResult(Success(new { Updated = 0 }));
        }

        var now = DateTime.UtcNow;
        foreach (var row in unreadRows)
        {
            row.is_read = true;
            row.read_at = now;
        }

        await _db.SaveChangesAsync();

        return new OkObjectResult(Success(new
        {
            Updated = unreadRows.Count,
            ReadAt = now
        }));
    }
}
