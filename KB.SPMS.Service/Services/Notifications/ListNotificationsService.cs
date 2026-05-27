using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.Notifications;

public class ListNotificationsService : SpmsCommandServiceBase<ListNotificationsRequest>
{
    public ListNotificationsService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(ListNotificationsRequest request)
    {
        var currentUserId = await ResolveCurrentUserIdAsync();
        if (!currentUserId.HasValue)
        {
            return new NotFoundObjectResult(Failure("Current user is not mapped in app_users."));
        }

        var (safePage, safePageSize, skip) = NormalizePaging(request.Page, request.PageSize);

        var query = _db.notifications
            .AsNoTracking()
            .Where(notification => notification.user_id == currentUserId.Value);

        var total = await query.LongCountAsync();

        var rows = await query
            .OrderByDescending(notification => notification.created_at)
            .Skip(skip)
            .Take(safePageSize)
            .Select(notification => new
            {
                Id = notification.id,
                Channel = notification.channel,
                Title = notification.title,
                Message = notification.message,
                EntityType = notification.entity_type,
                EntityId = notification.entity_id,
                IsRead = notification.is_read,
                CreatedAt = notification.created_at,
                ReadAt = notification.read_at
            })
            .ToListAsync();

        return new OkObjectResult(Paged(rows.Select(item => (object)item).ToList(), total, safePage, safePageSize));
    }
}
