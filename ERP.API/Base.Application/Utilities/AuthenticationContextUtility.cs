using Base.Domain.Entities.Identity;
using Base.Domain.Enums;
using Base.Shared.Constants;

namespace Base.Application.Utilities;

public static class AuthenticationContextUtility
{
    public static bool IsValidOrganizationalContext(this AuthenticationContext authContext)
    {
        return authContext.User.OrganizationId
            != SeedDataConstants.Organization_ID_SuperOrganization;
    }

    public static bool IsSuperAdminUser(this AuthenticationContext authContext)
    {
        //return authContext.User.UserRoles.Any(x => x.RoleId == BuiltInRoles.SuperAdmin);
        return authContext.User.UserType == UserTypeEnum.SuperAdmin;
    }

    public static bool IsTenantAdminUser(this AuthenticationContext authContext)
    {
        //return authContext.User.UserRoles.Any(x => x.RoleId == BuiltInRoles.TenantAdmin);
        return authContext.User.UserType == UserTypeEnum.Admin;
    }

    public static bool IsDataAdminUser(this AuthenticationContext authContext)
    {
        return authContext.User.UserType == UserTypeEnum.User;
        //&& authContext.User.MemberId.IsNullOrBlank();
    }

    public static string GetOrganizationId(this AuthenticationContext authContext)
    {
        return authContext.User.OrganizationId;
    }
}
