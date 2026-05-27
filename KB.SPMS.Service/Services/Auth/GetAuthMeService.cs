using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;

namespace KB.SPMS.Service.Auth;

public class GetAuthMeService : SpmsCommandServiceBase<GetAuthMeRequest>
{
    public GetAuthMeService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(GetAuthMeRequest request)
    {
        var claimRoles = ResolveRoleClaims(CurrentPrincipal());
        var currentUser = await FindCurrentUserAsync();

        if (currentUser is null)
        {
            var fallbackData = new
            {
                ExternalUserId = ResolveExternalUserId(),
                Username = ResolveUsername(),
                DisplayName = ResolveDisplayName(),
                Roles = claimRoles,
                Source = "token-claims"
            };

            return new OkObjectResult(Success(fallbackData, "User mapping not found in app_users. Returned token profile."));
        }

        var roles = await GetUserRolesAsync(currentUser.id);
        var permissions = await GetPermissionsForUserAsync(currentUser.id);

        var data = new
        {
            Id = currentUser.id,
            ExternalUserId = currentUser.external_user_id,
            Username = currentUser.username,
            DisplayName = currentUser.display_name,
            Email = currentUser.email,
            IsActive = currentUser.is_active,
            SupervisorUserId = currentUser.supervisor_user_id,
            Roles = roles,
            Permissions = permissions
        };

        return new OkObjectResult(Success(data));
    }
}
