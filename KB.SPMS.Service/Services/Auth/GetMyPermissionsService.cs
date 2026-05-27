using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;

namespace KB.SPMS.Service.Auth;

public class GetMyPermissionsService : SpmsCommandServiceBase<GetMyPermissionsRequest>
{
    public GetMyPermissionsService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(GetMyPermissionsRequest request)
    {
        var currentUser = await FindCurrentUserAsync();
        var permissions = currentUser is null
            ? await GetPermissionsForRoleCodesAsync(ResolveRoleClaims(CurrentPrincipal()))
            : await GetPermissionsForUserAsync(currentUser.id);

        return new OkObjectResult(Success(permissions));
    }
}
