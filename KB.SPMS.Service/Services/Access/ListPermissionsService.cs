using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.Access;

public class ListPermissionsService : SpmsCommandServiceBase<ListPermissionsRequest>
{
    public ListPermissionsService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(ListPermissionsRequest request)
    {
        var rows = await _db.permissions
            .AsNoTracking()
            .OrderBy(permission => permission.module)
            .ThenBy(permission => permission.action)
            .Select(permission => new
            {
                Id = permission.id,
                Code = permission.code,
                Name = permission.name,
                Module = permission.module,
                Action = permission.action,
                UpdatedAt = permission.updated_at
            })
            .ToListAsync();

        return new OkObjectResult(Success(rows));
    }
}
