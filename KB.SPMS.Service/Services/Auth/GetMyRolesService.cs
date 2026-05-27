using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;

namespace KB.SPMS.Service.Auth;

public class GetMyRolesService : SpmsCommandServiceBase<GetMyRolesRequest>
{
    public GetMyRolesService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(GetMyRolesRequest request)
    {
        var claimRoles = ResolveRoleClaims(CurrentPrincipal());
        var currentUser = await FindCurrentUserAsync();
        var dbRoles = currentUser is null ? [] : await GetUserRolesAsync(currentUser.id);

        if (dbRoles.Count == 0)
        {
            var fallback = claimRoles
                .Select(role => new { Code = role, Name = role, Source = "token-claims" })
                .ToList();

            return new OkObjectResult(Success(fallback));
        }

        var merged = dbRoles
            .Select(role => new { role.Id, role.Code, role.Name, Source = "database" })
            .Concat(claimRoles
                .Where(role => dbRoles.All(dbRole => !string.Equals(dbRole.Code, role, StringComparison.OrdinalIgnoreCase)))
                .Select(role => new { Id = 0L, Code = role, Name = role, Source = "token-claims" }))
            .ToList();

        return new OkObjectResult(Success(merged));
    }
}
