namespace Base.Shared.Constants;

public static class BuiltInRoles
{
    public const string SuperAdmin = "super_admin";

    //public const string TenantAdmin = "tenant_admin";
    //public const string DataAdmin = "data_admin";
    public const string Appuser = "app_user";
    public const string Anonymous = "anonymous";

    public static readonly string[] AllRoles = [SuperAdmin, Appuser, Anonymous]; //TenantAdmin, DataAdmin
}
