using KB.SPMS.Service.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace KB.SPMS.Service.Extensions;

public static class AuthorizationExtensions
{
    public static IServiceCollection AddRolePolicies(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.FallbackPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();

            options.AddPolicy(AppPolicies.UserMasterManage, policy =>
                policy.RequireRole(AppRoles.Administrator));

            options.AddPolicy(AppPolicies.GoodsReceivingCreate, policy =>
                policy.RequireRole(AppRoles.AdminOrSparePartsTeam));
            options.AddPolicy(AppPolicies.GoodsReceivingView, policy =>
                policy.RequireRole(AppRoles.AdminOrSparePartsTeam));
            options.AddPolicy(AppPolicies.GoodsReceivingEdit, policy =>
                policy.RequireRole(AppRoles.AdminOrSparePartsTeam));

            options.AddPolicy(AppPolicies.TransferCreate, policy =>
                policy.RequireRole(AppRoles.AdminOrSparePartsTeam));
            options.AddPolicy(AppPolicies.TransferView, policy =>
                policy.RequireRole(AppRoles.AdminOrSparePartsTeam));
            options.AddPolicy(AppPolicies.TransferEdit, policy =>
                policy.RequireRole(AppRoles.AdminOrSparePartsTeam));

            options.AddPolicy(AppPolicies.WorkOrderView, policy =>
                policy.RequireRole(AppRoles.All));
            options.AddPolicy(AppPolicies.PurchaseOrderView, policy =>
                policy.RequireRole(AppRoles.AdminOrSparePartsTeam));

            options.AddPolicy(AppPolicies.MaterialRequisitionCreate, policy =>
                policy.RequireRole(AppRoles.AdminSparePartsOrEngineer));
            options.AddPolicy(AppPolicies.MaterialRequisitionView, policy =>
                policy.RequireRole(AppRoles.AdminSparePartsOrEngineer));
            options.AddPolicy(AppPolicies.MaterialRequisitionEdit, policy =>
                policy.RequireRole(AppRoles.AdminOrSparePartsTeam));
            options.AddPolicy(AppPolicies.MaterialRequisitionDelete, policy =>
                policy.RequireRole(AppRoles.AdminOrSparePartsTeam));
            options.AddPolicy(AppPolicies.MaterialRequisitionConfirm, policy =>
                policy.RequireRole(AppRoles.AdminOrEngineer));
            options.AddPolicy(AppPolicies.MaterialRequisitionPost, policy =>
                policy.RequireRole(AppRoles.AdminOrSparePartsTeam));

            options.AddPolicy(AppPolicies.MaterialMasterView, policy =>
                policy.RequireRole(AppRoles.All));
            options.AddPolicy(AppPolicies.MaterialMasterUpdatePicture, policy =>
                policy.RequireRole(AppRoles.AdminOrSparePartsTeam));
        });

        return services;
    }
}
