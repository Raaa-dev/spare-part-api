using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.Access;

public class ListRolesService : SpmsCommandServiceBase<ListRolesRequest>
{
    public ListRolesService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(ListRolesRequest request)
    {
        var rows = await _db.roles
            .AsNoTracking()
            .OrderBy(role => role.name)
            .Select(role => new
            {
                Id = role.id,
                Code = role.code,
                Name = role.name,
                UpdatedAt = role.updated_at,
                PermissionCount = role.role_permissions.Count
            })
            .ToListAsync();

        return new OkObjectResult(Success(rows));
    }
}
