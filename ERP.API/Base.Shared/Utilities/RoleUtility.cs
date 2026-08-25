namespace Base.Shared.Utilities;

public static class RoleUtility
{
    public static string GetOrganizationRoleName(string displayName, string organizationId)
    {
        return $"{displayName}_{organizationId}";
    }

    public static string GetOrganizationRoleName(string roleName)
    {
        return roleName.Split('_')[0];
    }
}
