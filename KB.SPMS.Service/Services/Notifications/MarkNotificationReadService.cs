using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.Notifications;

public class MarkNotificationReadService : SpmsCommandServiceBase<MarkNotificationReadRequest>
{
    public MarkNotificationReadService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(MarkNotificationReadRequest request)
    {
        var currentUserId = await ResolveCurrentUserIdAsync();
        if (!currentUserId.HasValue)
        {
            return new NotFoundObjectResult(Failure("Current user is not mapped in app_users."));
        }

        var row = await _db.notifications
            .FirstOrDefaultAsync(notification =>
                notification.id == request.NotificationId
                && notification.user_id == currentUserId.Value);

        if (row is null)
        {
            return new NotFoundObjectResult(Failure($"Notification '{request.NotificationId}' was not found for current user."));
        }

        if (!row.is_read)
        {
            row.is_read = true;
            row.read_at = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }

        return new OkObjectResult(Success(new
        {
            Id = row.id,
            IsRead = row.is_read,
            ReadAt = row.read_at
        }));
    }
}
