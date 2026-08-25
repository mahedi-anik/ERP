using Base.Domain.Entities.Identity;
using Base.Domain.Enums;
using Base.Shared.Constants;
using Base.Shared.Utilities;
using Microsoft.AspNetCore.Identity;

namespace Application.DataModel.SeeDatas;

public static class SeedDataIdentity
{
    #region Properties

    #region Organization

    public static List<Organization> Organization
    {
        get
        {
            List<Organization> Organizations =
            [
                new Organization()
                {
                    Id = SeedDataConstants.Organization_ID_SuperOrganization,
                    Name = "Super organization",
                    Address = "Dhaka-1200",
                    EffectiveDate = SeedDataConstants.SystemStartDate,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    CreatedDate = SeedDataConstants.SystemStartDate,
                    IsActive = true,
                },
                new Organization()
                {
                    Id = SeedDataConstants.Organization_ID_FriendsZone,
                    Name = "Friend zone cooperative fund",
                    Address = "Rayer bag, Dhaka-1200",
                    EffectiveDate = SeedDataConstants.SystemStartDate,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    CreatedDate = SeedDataConstants.SystemStartDate,
                    IsActive = true,
                },
            ];

            return Organizations;
        }
    }

    public static List<OrganizationSetting> OrganizationSettings
    {
        get
        {
            List<OrganizationSetting> organizationSettings =
            [
                new OrganizationSetting()
                {
                    Id = SeedDataConstants.Organization_Settings_ID_FriendsZone,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                    ScheduleGenerationMode = ScheduleGenerationMode.Auto,
                },
            ];

            return organizationSettings;
        }
    }

    public static List<OrganizationScheduleGenerationRule> OrganizationScheduleGenerationRules
    {
        get
        {
            List<OrganizationScheduleGenerationRule> scheduleGenerationRules =
            [
                new OrganizationScheduleGenerationRule()
                {
                    Id = SeedDataConstants.Organization_PaymentRule1_FriendsZone,
                    ScheduleType = ScheduleTypeEnum.Monthly,
                    Amount = 5000,
                    NumberOfDaysToPay = 20,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                    PenaltyAmount = 500,
                    PenaltyRecurrence = PenaltyRecurrence.OneTime,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    CreatedDate = SeedDataConstants.SystemStartDate,
                    IsActive = true,
                },
                new OrganizationScheduleGenerationRule()
                {
                    Id = SeedDataConstants.Organization_PaymentRule2_FriendsZone,
                    ScheduleType = ScheduleTypeEnum.HalfYearly,
                    Amount = 20000,
                    NumberOfDaysToPay = 30,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                    PenaltyAmount = 2000,
                    PenaltyRecurrence = PenaltyRecurrence.OneTime,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    CreatedDate = SeedDataConstants.SystemStartDate,
                    IsActive = true,
                },
            ];

            return scheduleGenerationRules;
        }
    }

    #endregion

    public static List<AppUser> Users
    {
        get
        {
            List<AppUser> users =
            [
                new()
                {
                    Id = SeedDataConstants.UserId_SuperAdmin,
                    FirstName = "Super",
                    LastName = "Admin",
                    DisplayName = "Super Admin",
                    UserName = "super.admin",
                    NormalizedUserName = new UpperInvariantLookupNormalizer().NormalizeEmail(
                        "super.admin"
                    ),
                    Email = "super.admin@gmail.com",
                    NormalizedEmail = new UpperInvariantLookupNormalizer().NormalizeEmail(
                        "super_admin@gmail.com"
                    ),
                    PhoneNumber = "01770037300",
                    PhoneNumberConfirmed = true,
                    EmailConfirmed = true,
                    OrganizationId = SeedDataConstants.Organization_ID_SuperOrganization,
                    UserType = UserTypeEnum.SuperAdmin,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    CreatedDate = SeedDataConstants.SystemStartDate,
                    IsActive = true,
                },
                new()
                {
                    Id = SeedDataConstants.UserId_FriendsZone_Admin,
                    FirstName = "Admin",
                    LastName = "FZ",
                    DisplayName = "Admin FZ",
                    UserName = "admin-fz",
                    NormalizedUserName = new UpperInvariantLookupNormalizer().NormalizeEmail(
                        "Admin-FZ"
                    ),
                    Email = "admin-fz@gmail.com",
                    NormalizedEmail = new UpperInvariantLookupNormalizer().NormalizeEmail(
                        "admin-fz@gmail.com"
                    ),
                    PhoneNumber = "01775641416",
                    PhoneNumberConfirmed = true,
                    EmailConfirmed = true,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                    UserType = UserTypeEnum.Admin,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    CreatedDate = SeedDataConstants.SystemStartDate,
                    IsActive = true,
                },
                new()
                {
                    Id = SeedDataConstants.UserId_FriendsZone_User,
                    FirstName = "User",
                    LastName = "FZ",
                    DisplayName = "User FZ",
                    UserName = "user-fz",
                    NormalizedUserName = new UpperInvariantLookupNormalizer().NormalizeEmail(
                        "User-FZ"
                    ),
                    Email = "user-fz@gmail.com",
                    NormalizedEmail = new UpperInvariantLookupNormalizer().NormalizeEmail(
                        "user-fz@gmail.com"
                    ),
                    PhoneNumber = "01775641416",
                    PhoneNumberConfirmed = true,
                    EmailConfirmed = true,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                    UserType = UserTypeEnum.User,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    CreatedDate = SeedDataConstants.SystemStartDate,
                    IsActive = true,
                },
            ];
            var hasher = new PasswordHasher<AppUser>();
            foreach (var user in users)
            {
                user.PasswordHash = hasher.HashPassword(user, "admin@123");
            }

            return users;
        }
    }

    public static List<AppRole> Roles
    {
        get
        {
            List<AppRole> roles =
            [
                new()
                {
                    Id = BuiltInRoles.SuperAdmin,
                    Name = "Super Admin",
                    NormalizedName = new UpperInvariantLookupNormalizer().NormalizeName(
                        "Super Admin"
                    ),
                    OrganizationId = SeedDataConstants.Organization_ID_SuperOrganization,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    CreatedDate = SeedDataConstants.SystemStartDate,
                    IsActive = true,
                },
                //new()
                //{
                //    Id = BuiltInRoles.TenantAdmin,
                //    Name = "Tenant Admin",
                //    NormalizedName = new UpperInvariantLookupNormalizer().NormalizeName(
                //        "Tenant Admin"
                //    ),
                //    OrganizationId = SeedDataConstants.Organization_ID_SuperOrganization,
                //    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                //    CreatedDate = SeedDataConstants.SystemStartDate,
                //    IsActive = true,
                //},
                new()
                {
                    Id = SeedDataConstants.RoleId_FriendsZone_Admin,
                    Name = "Admin",
                    NormalizedName = new UpperInvariantLookupNormalizer().NormalizeName(
                        RoleUtility.GetOrganizationRoleName(
                            "Admin",
                            SeedDataConstants.Organization_ID_FriendsZone
                        )
                    ),
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    CreatedDate = SeedDataConstants.SystemStartDate,
                    IsActive = true,
                },
                new()
                {
                    Id = SeedDataConstants.RoleId_FriendsZone_User,
                    Name = "User",
                    NormalizedName = new UpperInvariantLookupNormalizer().NormalizeName(
                        RoleUtility.GetOrganizationRoleName(
                            "User",
                            SeedDataConstants.Organization_ID_FriendsZone
                        )
                    ),
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    CreatedDate = SeedDataConstants.SystemStartDate,
                    IsActive = true,
                },
            ];
            return roles;
        }
    }

    public static List<UserRoleMap> UserRolMaps
    {
        get
        {
            List<UserRoleMap> userRoles =
            [
                new()
                {
                    UserId = SeedDataConstants.UserId_SuperAdmin,
                    RoleId = BuiltInRoles.SuperAdmin,
                },
                //new()
                //{
                //    UserId = SeedDataConstants.UserId_FriendsZone_Admin,
                //    RoleId = BuiltInRoles.TenantAdmin,
                //},
                new()
                {
                    UserId = SeedDataConstants.UserId_FriendsZone_Admin,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    UserId = SeedDataConstants.UserId_FriendsZone_User,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_User,
                },
            ];
            return userRoles;
        }
    }

    public static List<EntitySubscriptionSetting> UserEntityMaps =>
        [
            //new()
            //{
            //    SubscriberId = SeedDataConstants.UserId_FriendsZone_User,
            //    SubscriberType = SubscriberType.USER,
            //    EntityId = SeedDataConstants.MemberId_MahediHassan,
            //    EntityType = EntityTypeEnum.Member,
            //},
        ];

    public static List<AppModule> AppModules
    {
        get
        {
            List<AppModule> appModules =
            [
                new()
                {
                    Id = ModuleConstants.Module_Dashboard_MenuGroup,
                    ModuleType = ModuleTypeEnum.Menu_Group,
                    Title = "Dashboard",
                    Path = "",
                    Icon = "home",
                    IconType = "material-icons-two-tone",
                    Order = 1,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Dashboard,
                    ModuleType = ModuleTypeEnum.Dashboard,
                    Title = "Admin",
                    Path = "/dashboard",
                    Icon = "",
                    IconType = "",
                    ParentModuleId = ModuleConstants.Module_Dashboard_MenuGroup,
                    Order = 1,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_UserManagement_MenuGroup,
                    ModuleType = ModuleTypeEnum.Menu_Group,
                    Title = "User Management",
                    Path = "",
                    Icon = "account_circle",
                    IconType = "material-icons-two-tone",
                    Order = 2,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_UserManagement_Organization,
                    ModuleType = ModuleTypeEnum.UserManagement_User,
                    Title = "Organization",
                    Path = "/uam/organization",
                    Icon = "",
                    IconType = "",
                    ParentModuleId = ModuleConstants.Module_UserManagement_MenuGroup,
                    Order = 1,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_UserManagement_OrganizationAdd,
                    ModuleType = ModuleTypeEnum.UserManagement_User,
                    Title = "",
                    Path = "/uam/organization/add",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_UserManagement_MenuGroup,
                    Order = 1,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_UserManagement_OrganizationEdit,
                    ModuleType = ModuleTypeEnum.UserManagement_User,
                    Title = "",
                    Path = "/uam/organization/edit",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_UserManagement_MenuGroup,
                    Order = 1,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_UserManagement_OrganizationSetting,
                    ModuleType = ModuleTypeEnum.UserManagement_User,
                    Title = "Organization settings",
                    Path = "/uam/organization-setting",
                    IsMenuItem = false,
                    IconType = "",
                    ParentModuleId = ModuleConstants.Module_UserManagement_MenuGroup,
                    Order = 2,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_UserManagement_Role,
                    ModuleType = ModuleTypeEnum.UserManagement_User,
                    Title = "Role",
                    Path = "/uam/role",
                    Icon = "",
                    IconType = "",
                    ParentModuleId = ModuleConstants.Module_UserManagement_MenuGroup,
                    Order = 3,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_UserManagement_RoleAdd,
                    ModuleType = ModuleTypeEnum.UserManagement_User,
                    Title = "",
                    Path = "/uam/role/add",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_UserManagement_MenuGroup,
                    Order = 3,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_UserManagement_RoleEdit,
                    ModuleType = ModuleTypeEnum.UserManagement_User,
                    Title = "",
                    Path = "/uam/role/edit",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_UserManagement_MenuGroup,
                    Order = 3,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_UserManagement_User,
                    ModuleType = ModuleTypeEnum.UserManagement_User,
                    Title = "User",
                    Path = "/uam/user",
                    Icon = "",
                    IconType = "",
                    ParentModuleId = ModuleConstants.Module_UserManagement_MenuGroup,
                    Order = 4,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_UserManagement_UserAdd,
                    ModuleType = ModuleTypeEnum.UserManagement_User,
                    Title = "",
                    Path = "/uam/user/add",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_UserManagement_MenuGroup,
                    Order = 4,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_UserManagement_UserEdit,
                    ModuleType = ModuleTypeEnum.UserManagement_User,
                    Title = "",
                    Path = "/uam/user/edit",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_UserManagement_MenuGroup,
                    Order = 4,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                //new AppModuleModel() { Id = 2, ModuleType = ModuleTypeEnum.UserManagement, ModuleCode = "SYS.USERMANAGEMENT", LinkText = "User Management", Order = 2, Icon = "flaticon-users-1", CreatedBy = Constants.SuperAdmin_UserId },
                //new AppModuleModel() { Id = 3, ModuleType = ModuleTypeEnum.UserManagement, ModuleCode = "SYS.USERMANAGEMENT.USER-LIST", LinkText = "User", URL = "/user-management/user-list", Icon = "", Order = 1, ParentModuleId = 2, CreatedBy = Constants.SuperAdmin_UserId },
                //new AppModuleModel() { Id = 4, ModuleType = ModuleTypeEnum.UserManagement, ModuleCode = "SYS.USERMANAGEMENT.USER-CREATE", LinkText = "Create User", URL = "/user-management/user-create", IsMenuItem = false, Icon = "", Order = 1, ParentModuleId = 3, CreatedBy = Constants.SuperAdmin_UserId },
                //new AppModuleModel() { Id = 5, ModuleType = ModuleTypeEnum.UserManagement, ModuleCode = "SYS.USERMANAGEMENT.USER-EDIT", LinkText = "Edit User", URL = "/user-management/user-edit", IsMenuItem = false, Icon = "", Order = 1, ParentModuleId = 3, CreatedBy = Constants.SuperAdmin_UserId },
                //new AppModuleModel() { Id = 6, ModuleType = ModuleTypeEnum.UserManagement, ModuleCode = "SYS.USERMANAGEMENT.ROLE-LIST", LinkText = "Role", URL = "/user-management/role-list", Icon = "", Order = 2, ParentModuleId = 2, CreatedBy = Constants.SuperAdmin_UserId },
                //new AppModuleModel() { Id = 7, ModuleType = ModuleTypeEnum.UserManagement, ModuleCode = "SYS.USERMANAGEMENT.ROLE-CREATE", LinkText = "Create Role", URL = "/user-management/role-create", IsMenuItem = false, Icon = "", Order = 1, ParentModuleId = 6, CreatedBy = Constants.SuperAdmin_UserId },
                //new AppModuleModel() { Id = 8, ModuleType = ModuleTypeEnum.UserManagement, ModuleCode = "SYS.USERMANAGEMENT.ROLE-EDIT", LinkText = "Edit Role", URL = "/user-management/role-edit", IsMenuItem = false, Icon = "", Order = 2, ParentModuleId = 6, CreatedBy = Constants.SuperAdmin_UserId },
                //new AppModuleModel() { Id = 9, ModuleType = ModuleTypeEnum.UserManagement, ModuleCode = "SYS.USERMANAGEMENT.MODULE-LIST", LinkText = "Module", URL = "/user-management/module-list", Icon = "", Order = 3, ParentModuleId = 2, CreatedBy = Constants.SuperAdmin_UserId },
                //new AppModuleModel() { Id = 10, ModuleType = ModuleTypeEnum.UserManagement, ModuleCode = "SYS.USERMANAGEMENT.MODULE-CREATE", LinkText = "Create Module", URL = "/user-management/module-create", IsMenuItem = false, Icon = "", Order = 1, ParentModuleId = 9, CreatedBy = Constants.SuperAdmin_UserId },
                //new AppModuleModel() { Id = 11, ModuleType = ModuleTypeEnum.UserManagement, ModuleCode = "SYS.USERMANAGEMENT.MODULE-EDIT", LinkText = "Edit Module", URL = "/user-management/module-edit", IsMenuItem = false, Icon = "", Order = 2, ParentModuleId = 9, CreatedBy = Constants.SuperAdmin_UserId },
                //new AppModuleModel() { Id = 12, ModuleType = ModuleTypeEnum.UserManagement, ModuleCode = "SYS.USERMANAGEMENT.RESOURCE-LIST", LinkText = "Resource", URL = "/user-management/resource-list", Icon = "", Order = 4, ParentModuleId = 2, CreatedBy = Constants.SuperAdmin_UserId },
                //new AppModuleModel() { Id = 13, ModuleType = ModuleTypeEnum.UserManagement, ModuleCode = "SYS.USERMANAGEMENT.RESOURCE-CREATE", LinkText = "Create Resource", URL = "/user-management/resource-create", IsMenuItem = false, Icon = "", Order = 1, ParentModuleId = 12, CreatedBy = Constants.SuperAdmin_UserId },
                //new AppModuleModel() { Id = 14, ModuleType = ModuleTypeEnum.UserManagement, ModuleCode = "SYS.USERMANAGEMENT.RESOURCE-EDIT", LinkText = "Edit Resource", URL = "/user-management/resource-edit", IsMenuItem = false, Icon = "", Order = 2, ParentModuleId = 12, CreatedBy = Constants.SuperAdmin_UserId },
                //new AppModuleModel() { Id = 15, ModuleType = ModuleTypeEnum.UserManagement, ModuleCode = "SYS.USERMANAGEMENT.ACCESSLEVEL", LinkText = "Access level", URL = "/user-management/access-level", Icon = "", Order = 5, ParentModuleId = 2, CreatedBy = Constants.SuperAdmin_UserId },
                //new AppModuleModel() { Id = 51, ModuleType = ModuleTypeEnum.UserManagement, ModuleCode = "SYS.USERMANAGEMENT.USER-TAGGGING", LinkText = "User Tagging", URL = "/user-management/user-tagging", Icon = "", Order = 2, ParentModuleId = 2, CreatedBy = Constants.SuperAdmin_UserId },

                new()
                {
                    Id = ModuleConstants.Module_Accounts_MenuGroup,
                    ModuleType = ModuleTypeEnum.Menu_Group,
                    Title = "Accounting",
                    Path = "",
                    Icon = "account_balance",
                    IconType = "material-icons-two-tone",
                    Order = 9,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Accounts_FinancialYear,
                    ModuleType = ModuleTypeEnum.Accounts_FinancialYear,
                    Title = "Financial Year",
                    Path = "/accounting/financial-year/list",
                    Icon = "",
                    IconType = "",
                    ParentModuleId = ModuleConstants.Module_Accounts_MenuGroup,
                    Order = 1,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Accounts_FinancialYearAdd,
                    ModuleType = ModuleTypeEnum.Accounts_FinancialYear,
                    Title = "Add Financial Year",
                    Path = "/accounting/financial-year/add",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Accounts_MenuGroup,
                    Order = 2,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Accounts_FinancialYearEdit,
                    ModuleType = ModuleTypeEnum.Accounts_FinancialYear,
                    Title = "Edit Financial Year",
                    Path = "/accounting/financial-year/edit",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Accounts_MenuGroup,
                    Order = 3,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Accounts_AccountHead,
                    ModuleType = ModuleTypeEnum.Accounts_AccountHead,
                    Title = "Accounts Head",
                    Path = "/accounting/accounts-head-type/list",
                    Icon = "",
                    IconType = "",
                    ParentModuleId = ModuleConstants.Module_Accounts_MenuGroup,
                    Order = 4,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Accounts_AccountHeadAdd,
                    ModuleType = ModuleTypeEnum.Accounts_AccountHead,
                    Title = "Add Accounts Head",
                    Path = "/accounting/accounts-head-type/add",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Accounts_MenuGroup,
                    Order = 5,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Accounts_AccountHeadEdit,
                    ModuleType = ModuleTypeEnum.Accounts_AccountHead,
                    Title = "Edit Accounts Head",
                    Path = "/accounting/accounts-head-type/edit",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Accounts_MenuGroup,
                    Order = 6,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Accounts_AccountSubHead,
                    ModuleType = ModuleTypeEnum.Accounts_AccountSubHead,
                    Title = "Accounts Sub Head",
                    Path = "/accounting/accounts-sub-head-type/list",
                    Icon = "",
                    IconType = "",
                    ParentModuleId = ModuleConstants.Module_Accounts_MenuGroup,
                    Order = 7,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Accounts_AccountSubHeadAdd,
                    ModuleType = ModuleTypeEnum.Accounts_AccountSubHead,
                    Title = "Add Accounts Sub Head",
                    Path = "/accounting/accounts-sub-head-type/add",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Accounts_MenuGroup,
                    Order = 8,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Accounts_AccountSubHeadEdit,
                    ModuleType = ModuleTypeEnum.Accounts_AccountSubHead,
                    Title = "Edit Accounts Sub Head",
                    Path = "/accounting/accounts-sub-head-type/edit",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Accounts_MenuGroup,
                    Order = 9,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Accounts_TransactionHead,
                    ModuleType = ModuleTypeEnum.Accounts_TransactionHead,
                    Title = "Transaction Head",
                    Path = "/accounting/transaction-head/list",
                    Icon = "",
                    IconType = "",
                    ParentModuleId = ModuleConstants.Module_Accounts_MenuGroup,
                    Order = 10,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Accounts_TransactionHeadAdd,
                    ModuleType = ModuleTypeEnum.Accounts_TransactionHead,
                    Title = "Add Transaction Head",
                    Path = "/accounting/transaction-head/add",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Accounts_MenuGroup,
                    Order = 11,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Accounts_TransactionHeadEdit,
                    ModuleType = ModuleTypeEnum.Accounts_TransactionHead,
                    Title = "Edit Transaction Head",
                    Path = "/accounting/transaction-head/edit",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Accounts_MenuGroup,
                    Order = 12,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Accounts_Voucher_MenuGroup,
                    ModuleType = ModuleTypeEnum.Menu_Group,
                    Title = "Vouchers",
                    Path = "/",
                    Icon = "",
                    IconType = "",
                    Order = 1,
                    ParentModuleId = ModuleConstants.Module_Accounts_MenuGroup,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Accounts_CreditVoucher,
                    ModuleType = ModuleTypeEnum.Accounts_Voucher,
                    Title = "Credit Voucher",
                    Path = "/accounting/creditVoucher/list",
                    Icon = "",
                    IconType = "",
                    ParentModuleId = ModuleConstants.Module_Accounts_Voucher_MenuGroup,
                    Order = 1,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Accounts_CreditVoucherAdd,
                    ModuleType = ModuleTypeEnum.Accounts_Voucher,
                    Title = "Add Credit Voucher",
                    Path = "/accounting/creditVoucher/add",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Accounts_Voucher_MenuGroup,
                    Order = 2,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Accounts_CreditVoucherEdit,
                    ModuleType = ModuleTypeEnum.Accounts_Voucher,
                    Title = "Edit Credit Voucher",
                    Path = "/accounting/creditVoucher/edit",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Accounts_Voucher_MenuGroup,
                    Order = 3,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Accounts_DebitVoucher,
                    ModuleType = ModuleTypeEnum.Accounts_Voucher,
                    Title = "Debit Voucher",
                    Path = "/accounting/debitVoucher/list",
                    Icon = "",
                    IconType = "",
                    ParentModuleId = ModuleConstants.Module_Accounts_Voucher_MenuGroup,
                    Order = 4,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Accounts_DebitVoucherAdd,
                    ModuleType = ModuleTypeEnum.Accounts_Voucher,
                    Title = "Add Debit Voucher",
                    Path = "/accounting/debitVoucher/add",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Accounts_Voucher_MenuGroup,
                    Order = 5,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Accounts_DebitVoucherEdit,
                    ModuleType = ModuleTypeEnum.Accounts_Voucher,
                    Title = "Edit Debit Voucher",
                    Path = "/accounting/debitVoucher/edit",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Accounts_Voucher_MenuGroup,
                    Order = 6,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Accounts_JournalVoucher,
                    ModuleType = ModuleTypeEnum.Accounts_Voucher,
                    Title = "Journal Voucher",
                    Path = "/accounting/journalVoucher-list",
                    Icon = "",
                    IconType = "",
                    ParentModuleId = ModuleConstants.Module_Accounts_Voucher_MenuGroup,
                    Order = 7,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Accounts_JournalVoucherAdd,
                    ModuleType = ModuleTypeEnum.Accounts_Voucher,
                    Title = "Add Journal Voucher",
                    Path = "/accounting/journalVoucher/add",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Accounts_Voucher_MenuGroup,
                    Order = 8,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Accounts_JournalVoucherEdit,
                    ModuleType = ModuleTypeEnum.Accounts_Voucher,
                    Title = "Edit Journal Voucher",
                    Path = "/accounting/journalVoucher/edit",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Accounts_Voucher_MenuGroup,
                    Order = 9,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Company_MenuGroup,
                    ModuleType = ModuleTypeEnum.Menu_Group,
                    Title = "Company Setup",
                    Path = "/",
                    Icon = "",
                    IconType = "",
                    Order = 1,
                    ParentModuleId = ModuleConstants.Module_Company_MenuGroup,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Company_Company,
                    ModuleType = ModuleTypeEnum.Company,
                    Title = "Company",
                    Path = "/company/company-list",
                    Icon = "",
                    IconType = "",
                    ParentModuleId = ModuleConstants.Module_Company_MenuGroup,
                    Order = 1,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Company_CompanyAdd,
                    ModuleType = ModuleTypeEnum.Company,
                    Title = "Add New Company",
                    Path = "/company/company/add",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Company_MenuGroup,
                    Order = 2,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Company_CompanyEdit,
                    ModuleType = ModuleTypeEnum.Company,
                    Title = "Edit Company",
                    Path = "/company/company/edit",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Company_MenuGroup,
                    Order = 3,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Company_Branch,
                    ModuleType = ModuleTypeEnum.Company,
                    Title = "Branch",
                    Path = "/company/branch-list",
                    Icon = "",
                    IconType = "",
                    ParentModuleId = ModuleConstants.Module_Company_MenuGroup,
                    Order = 4,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Company_BranchAdd,
                    ModuleType = ModuleTypeEnum.Company,
                    Title = "Add New Branch",
                    Path = "/company/branch/add",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Company_MenuGroup,
                    Order = 5,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Company_BranchEdit,
                    ModuleType = ModuleTypeEnum.Company,
                    Title = "Edit Branch",
                    Path = "/company/branch/edit",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Company_MenuGroup,
                    Order = 6,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Inventory_MenuGroup,
                    ModuleType = ModuleTypeEnum.Menu_Group,
                    Title = "Product Setup",
                    Path = "/",
                    Icon = "",
                    IconType = "",
                    Order = 1,
                    ParentModuleId = ModuleConstants.Module_Inventory_MenuGroup,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Inventory_UnitOfMeasurement,
                    ModuleType = ModuleTypeEnum.Inventory_Product_Setup,
                    Title = "Unit Of Measurements",
                    Path = "/unitOfMeasurement/unitOfMeasurement-list",
                    Icon = "",
                    IconType = "",
                    ParentModuleId = ModuleConstants.Module_Inventory_MenuGroup,
                    Order = 1,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Inventory_UnitOfMeasurementAdd,
                    ModuleType = ModuleTypeEnum.Inventory_Product_Setup,
                    Title = "Add New Unit Of Measurement",
                    Path = "/unitOfMeasurement/unitOfMeasurement/add",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Inventory_MenuGroup,
                    Order = 2,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Inventory_UnitOfMeasurementEdit,
                    ModuleType = ModuleTypeEnum.Inventory_Product_Setup,
                    Title = "Edit Unit Of Measurement",
                    Path = "/unitOfMeasurement/unitOfMeasurement/edit",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Inventory_MenuGroup,
                    Order = 3,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Inventory_ProductCategory,
                    ModuleType = ModuleTypeEnum.Inventory_Product_Setup,
                    Title = "Product Categories",
                    Path = "/productCategory/productCategory-list",
                    Icon = "",
                    IconType = "",
                    ParentModuleId = ModuleConstants.Module_Inventory_MenuGroup,
                    Order = 4,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Inventory_ProductCategoryAdd,
                    ModuleType = ModuleTypeEnum.Inventory_Product_Setup,
                    Title = "Add New Product Category",
                    Path = "/productCategory/productCategory/add",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Inventory_MenuGroup,
                    Order = 5,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Inventory_ProductCategoryEdit,
                    ModuleType = ModuleTypeEnum.Inventory_Product_Setup,
                    Title = "Edit Product Category",
                    Path = "/productCategory/productCategory/edit",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Inventory_MenuGroup,
                    Order = 6,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Inventory_ProductBrand,
                    ModuleType = ModuleTypeEnum.Inventory_Product_Setup,
                    Title = "Product Brands",
                    Path = "/productBrand/productBrand-list",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Inventory_MenuGroup,
                    Order = 7,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Inventory_ProductBrandAdd,
                    ModuleType = ModuleTypeEnum.Inventory_Product_Setup,
                    Title = "Add New Product Brand",
                    Path = "/productBrand/productBrand/add",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Inventory_MenuGroup,
                    Order = 8,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Inventory_ProductBrandEdit,
                    ModuleType = ModuleTypeEnum.Inventory_Product_Setup,
                    Title = "Edit Product Brand",
                    Path = "/productBrand/productBrand/edit",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Inventory_MenuGroup,
                    Order = 9,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Inventory_Product,
                    ModuleType = ModuleTypeEnum.Inventory_Product_Setup,
                    Title = "Products",
                    Path = "/product/product-list",
                    Icon = "",
                    IconType = "",
                    ParentModuleId = ModuleConstants.Module_Inventory_MenuGroup,
                    Order = 10,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Inventory_ProductAdd,
                    ModuleType = ModuleTypeEnum.Inventory_Product_Setup,
                    Title = "Add New Product",
                    Path = "/product/product/add",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Inventory_MenuGroup,
                    Order = 11,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Inventory_ProductEdit,
                    ModuleType = ModuleTypeEnum.Inventory_Product_Setup,
                    Title = "Edit Product",
                    Path = "/product/product/edit",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Inventory_MenuGroup,
                    Order = 12,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Purchase_MenuGroup,
                    ModuleType = ModuleTypeEnum.Menu_Group,
                    Title = "Product Purchase",
                    Path = "/",
                    Icon = "",
                    IconType = "",
                    Order = 1,
                    ParentModuleId = ModuleConstants.Module_Purchase_MenuGroup,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Purchase_Warehouse,
                    ModuleType = ModuleTypeEnum.Inventory_Purchase,
                    Title = "Warehouses",
                    Path = "/warehouse/warehouse-list",
                    Icon = "",
                    IconType = "",
                    ParentModuleId = ModuleConstants.Module_Purchase_MenuGroup,
                    Order = 1,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Purchase_WarehouseAdd,
                    ModuleType = ModuleTypeEnum.Inventory_Purchase,
                    Title = "Add New Warehouse",
                    Path = "/warehouse/warehouse/add",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Purchase_MenuGroup,
                    Order = 2,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Purchase_WarehouseEdit,
                    ModuleType = ModuleTypeEnum.Inventory_Purchase,
                    Title = "Edit Warehouse",
                    Path = "/warehouse/warehouse/edit",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Purchase_MenuGroup,
                    Order = 3,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Purchase_Supplier,
                    ModuleType = ModuleTypeEnum.Inventory_Purchase,
                    Title = "Suppliers",
                    Path = "/supplier/supplier-list",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Purchase_MenuGroup,
                    Order = 4,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Purchase_SupplierAdd,
                    ModuleType = ModuleTypeEnum.Inventory_Purchase,
                    Title = "Add New Supplier",
                    Path = "/supplier/supplier/add",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Purchase_MenuGroup,
                    Order = 5,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Purchase_SupplierEdit,
                    ModuleType = ModuleTypeEnum.Inventory_Purchase,
                    Title = "Edit Supplier",
                    Path = "/supplier/supplier/edit",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Purchase_MenuGroup,
                    Order = 6,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Purchase_ProductPurchase,
                    ModuleType = ModuleTypeEnum.Inventory_Purchase,
                    Title = "Product Purchases",
                    Path = "/productPurchase/productPurchase-list",
                    Icon = "",
                    IconType = "",
                    ParentModuleId = ModuleConstants.Module_Purchase_MenuGroup,
                    Order = 7,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Purchase_ProductPurchaseAdd,
                    ModuleType = ModuleTypeEnum.Inventory_Purchase,
                    Title = "Add New Product Purchase",
                    Path = "/productPurchase/productPurchase/add",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Purchase_MenuGroup,
                    Order = 8,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Purchase_ProductPurchaseEdit,
                    ModuleType = ModuleTypeEnum.Inventory_Purchase,
                    Title = "Edit Product Purchase",
                    Path = "/productPurchase/productPurchase/edit",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Purchase_MenuGroup,
                    Order = 9,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Sales_MenuGroup,
                    ModuleType = ModuleTypeEnum.Menu_Group,
                    Title = "Product Sales",
                    Path = "/",
                    Icon = "",
                    IconType = "",
                    Order = 1,
                    ParentModuleId = ModuleConstants.Module_Sales_MenuGroup,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Sales_ProductSales,
                    ModuleType = ModuleTypeEnum.SalesOrder,
                    Title = "Product Sales",
                    Path = "/sales-order/sales-order-list",
                    Icon = "",
                    IconType = "",
                    ParentModuleId = ModuleConstants.Module_Sales_MenuGroup,
                    Order = 1,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Sales_ProductSalesAdd,
                    ModuleType = ModuleTypeEnum.SalesOrder,
                    Title = "Add New Sales",
                    Path = "/sales-order/sales-order/add",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Sales_MenuGroup,
                    Order = 2,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Sales_ProductSalesEdit,
                    ModuleType = ModuleTypeEnum.SalesOrder,
                    Title = "Edit Sales",
                    Path = "/sales-order/sales-order/edit",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Sales_MenuGroup,
                    Order = 3,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Sales_SalesReturn,
                    ModuleType = ModuleTypeEnum.SalesOrder,
                    Title = "Sales Return",
                    Path = "/sales-return/sales-return-list",
                    Icon = "",
                    IconType = "",
                    ParentModuleId = ModuleConstants.Module_Sales_MenuGroup,
                    Order = 4,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Sales_SalesReturnAdd,
                    ModuleType = ModuleTypeEnum.SalesOrder,
                    Title = "Add New Sales Return",
                    Path = "/sales-return/sales-return/add",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Sales_MenuGroup,
                    Order = 5,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_Sales_SalesReturnEdit,
                    ModuleType = ModuleTypeEnum.SalesOrder,
                    Title = "Edit Sales Return",
                    Path = "/sales-return/sales-return/edit",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Sales_MenuGroup,
                    Order = 6,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_HRM_MenuGroup,
                    ModuleType = ModuleTypeEnum.HRM,
                    Title = "HRM",
                    Path = "/",
                    Icon = "",
                    IconType = "",
                    Order = 1,
                    ParentModuleId = ModuleConstants.Module_HRM_MenuGroup,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_HRM_Department,
                    ModuleType = ModuleTypeEnum.HRM,
                    Title = "Departments",
                    Path = "/department/department-list",
                    Icon = "",
                    IconType = "",
                    ParentModuleId = ModuleConstants.Module_HRM_MenuGroup,
                    Order = 1,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_HRM_DepartmentAdd,
                    ModuleType = ModuleTypeEnum.HRM,
                    Title = "Add New Department",
                    Path = "/department/department/add",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_HRM_MenuGroup,
                    Order = 2,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_HRM_DepartmentEdit,
                    ModuleType = ModuleTypeEnum.HRM,
                    Title = "Edit Department",
                    Path = "/warehouse/warehouse/edit",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_HRM_MenuGroup,
                    Order = 3,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_HRM_Designation,
                    ModuleType = ModuleTypeEnum.HRM,
                    Title = "Designations",
                    Path = "/designation/Designation-list",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_HRM_MenuGroup,
                    Order = 4,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_HRM_DesignationAdd,
                    ModuleType = ModuleTypeEnum.HRM,
                    Title = "Add New Designation",
                    Path = "/designation/designation/add",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_HRM_MenuGroup,
                    Order = 5,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_HRM_DesignationEdit,
                    ModuleType = ModuleTypeEnum.HRM,
                    Title = "Edit Designation",
                    Path = "/designation/designation/edit",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_HRM_MenuGroup,
                    Order = 6,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_HRM_Employee,
                    ModuleType = ModuleTypeEnum.HRM,
                    Title = "Employees",
                    Path = "/employee/employee-list",
                    Icon = "",
                    IconType = "",
                    ParentModuleId = ModuleConstants.Module_HRM_MenuGroup,
                    Order = 7,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_HRM_EmployeeAdd,
                    ModuleType = ModuleTypeEnum.HRM,
                    Title = "Add New Employee",
                    Path = "/employee/employee/add",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_HRM_MenuGroup,
                    Order = 8,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_HRM_EmployeeEdit,
                    ModuleType = ModuleTypeEnum.HRM,
                    Title = "Edit Employee",
                    Path = "/employee/employee/edit",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_Purchase_MenuGroup,
                    Order = 9,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_CRM_MenuGroup,
                    ModuleType = ModuleTypeEnum.Menu_Group,
                    Title = "CRM",
                    Path = "/",
                    Icon = "",
                    IconType = "",
                    Order = 1,
                    ParentModuleId = ModuleConstants.Module_CRM_MenuGroup,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_CRM_CustomerCategory,
                    ModuleType = ModuleTypeEnum.CRM,
                    Title = "Customer Categories",
                    Path = "/customer-category/customer-category-list",
                    Icon = "",
                    IconType = "",
                    ParentModuleId = ModuleConstants.Module_CRM_MenuGroup,
                    Order = 1,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_CRM_CustomerCategoryAdd,
                    ModuleType = ModuleTypeEnum.CRM,
                    Title = "Add New Category",
                    Path = "/customer-category/customer-category/add",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_CRM_MenuGroup,
                    Order = 2,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_CRM_CustomerCategoryEdit,
                    ModuleType = ModuleTypeEnum.CRM,
                    Title = "Edit Category",
                    Path = "/customer-category/customer-category/edit",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_CRM_MenuGroup,
                    Order = 3,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_CRM_Customer,
                    ModuleType = ModuleTypeEnum.CRM,
                    Title = "Customers",
                    Path = "/customer/customer-list",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_CRM_MenuGroup,
                    Order = 4,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_CRM_CustomerAdd,
                    ModuleType = ModuleTypeEnum.CRM,
                    Title = "Add New Customer",
                    Path = "/customer/customer/add",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_CRM_MenuGroup,
                    Order = 5,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                },
                new()
                {
                    Id = ModuleConstants.Module_CRM_CustomerEdit,
                    ModuleType = ModuleTypeEnum.CRM,
                    Title = "Edit Customer",
                    Path = "/customer/customer/edit",
                    IsMenuItem = false,
                    ParentModuleId = ModuleConstants.Module_CRM_MenuGroup,
                    Order = 6,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                }
            ];

            return appModules;
        }
    }

    public static List<AppFeature> AppFeatures
    {
        get
        {
            List<AppFeature> features =
            [
                new()
                {
                    Id = FeatureConstants.Feature_Dashboard_MenuGroup,
                    Name = FeatureConstants.Feature_Dashboard_MenuGroup,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Dashboard,
                    Name = FeatureConstants.Feature_Dashboard,
                },
                new()
                {
                    Id = FeatureConstants.Feature_UserManagement_MenuGroup,
                    Name = FeatureConstants.Feature_UserManagement_MenuGroup,
                },
                new()
                {
                    Id = FeatureConstants.Feature_UserManagement_Organization,
                    Name = FeatureConstants.Feature_UserManagement_Organization,
                },
                new()
                {
                    Id = FeatureConstants.Feature_UserManagement_OrganizationAdd,
                    Name = FeatureConstants.Feature_UserManagement_OrganizationAdd,
                },
                new()
                {
                    Id = FeatureConstants.Feature_UserManagement_OrganizationEdit,
                    Name = FeatureConstants.Feature_UserManagement_OrganizationEdit,
                },
                new()
                {
                    Id = FeatureConstants.Feature_UserManagement_OrganizationDelete,
                    Name = FeatureConstants.Feature_UserManagement_OrganizationDelete,
                },
                new()
                {
                    Id = FeatureConstants.Feature_UserManagement_OrganizationSetting,
                    Name = FeatureConstants.Feature_UserManagement_OrganizationSetting,
                },
                new()
                {
                    Id = FeatureConstants.Feature_UserManagement_OrganizationSettingAdd,
                    Name = FeatureConstants.Feature_UserManagement_OrganizationSettingAdd,
                },
                new()
                {
                    Id = FeatureConstants.Feature_UserManagement_User,
                    Name = FeatureConstants.Feature_UserManagement_User,
                },
                new()
                {
                    Id = FeatureConstants.Feature_UserManagement_UserAdd,
                    Name = FeatureConstants.Feature_UserManagement_UserAdd,
                },
                new()
                {
                    Id = FeatureConstants.Feature_UserManagement_UserEdit,
                    Name = FeatureConstants.Feature_UserManagement_UserEdit,
                },
                new()
                {
                    Id = FeatureConstants.Feature_UserManagement_UserDelete,
                    Name = FeatureConstants.Feature_UserManagement_UserDelete,
                },
                new()
                {
                    Id = FeatureConstants.Feature_UserManagement_Role,
                    Name = FeatureConstants.Feature_UserManagement_Role,
                },
                new()
                {
                    Id = FeatureConstants.Feature_UserManagement_RoleAdd,
                    Name = FeatureConstants.Feature_UserManagement_RoleAdd,
                },
                new()
                {
                    Id = FeatureConstants.Feature_UserManagement_RoleEdit,
                    Name = FeatureConstants.Feature_UserManagement_RoleEdit,
                },
                new()
                {
                    Id = FeatureConstants.Feature_UserManagement_RoleDelete,
                    Name = FeatureConstants.Feature_UserManagement_RoleDelete,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_MenuGroup,
                    Name = FeatureConstants.Feature_Accounts_MenuGroup,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_FinancialYear,
                    Name = FeatureConstants.Feature_Accounts_FinancialYear,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_FinancialYearAdd,
                    Name = FeatureConstants.Feature_Accounts_FinancialYearAdd,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_FinancialYearEdit,
                    Name = FeatureConstants.Feature_Accounts_FinancialYearEdit,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_FinancialYearDelete,
                    Name = FeatureConstants.Feature_Accounts_FinancialYearDelete,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_AccountHead,
                    Name = FeatureConstants.Feature_Accounts_AccountHead,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_AccountHeadAdd,
                    Name = FeatureConstants.Feature_Accounts_AccountHeadAdd,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_AccountHeadEdit,
                    Name = FeatureConstants.Feature_Accounts_AccountHeadEdit,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_AccountHeadDelete,
                    Name = FeatureConstants.Feature_Accounts_AccountHeadDelete,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_AccountSubHead,
                    Name = FeatureConstants.Feature_Accounts_AccountSubHead,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_AccountSubHeadAdd,
                    Name = FeatureConstants.Feature_Accounts_AccountSubHeadAdd,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_AccountSubHeadEdit,
                    Name = FeatureConstants.Feature_Accounts_AccountSubHeadEdit,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_AccountSubHeadDelete,
                    Name = FeatureConstants.Feature_Accounts_AccountSubHeadDelete,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_TransactionHead,
                    Name = FeatureConstants.Feature_Accounts_TransactionHead,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_TransactionHeadAdd,
                    Name = FeatureConstants.Feature_Accounts_TransactionHeadAdd,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_TransactionHeadEdit,
                    Name = FeatureConstants.Feature_Accounts_TransactionHeadEdit,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_TransactionHeadDelete,
                    Name = FeatureConstants.Feature_Accounts_TransactionHeadDelete,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_FeeParticulars,
                    Name = FeatureConstants.Feature_Accounts_FeeParticulars,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_FeeParticularsAdd,
                    Name = FeatureConstants.Feature_Accounts_FeeParticularsAdd,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_FeeParticularsEdit,
                    Name = FeatureConstants.Feature_Accounts_FeeParticularsEdit,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_FeeParticularsDelete,
                    Name = FeatureConstants.Feature_Accounts_FeeParticularsDelete,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_FeesBook,
                    Name = FeatureConstants.Feature_Accounts_FeesBook,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_FeesBookAdd,
                    Name = FeatureConstants.Feature_Accounts_FeesBookAdd,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_FeesBookEdit,
                    Name = FeatureConstants.Feature_Accounts_FeesBookEdit,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_FeesBookDelete,
                    Name = FeatureConstants.Feature_Accounts_FeesBookDelete,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_Voucher_MenuGroup,
                    Name = FeatureConstants.Feature_Accounts_Voucher_MenuGroup,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_CreditVoucher,
                    Name = FeatureConstants.Feature_Accounts_CreditVoucher,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_CreditVoucherAdd,
                    Name = FeatureConstants.Feature_Accounts_CreditVoucherAdd,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_CreditVoucherEdit,
                    Name = FeatureConstants.Feature_Accounts_CreditVoucherEdit,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_CreditVoucherDelete,
                    Name = FeatureConstants.Feature_Accounts_CreditVoucherDelete,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_DebitVoucher,
                    Name = FeatureConstants.Feature_Accounts_DebitVoucher,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_DebitVoucherAdd,
                    Name = FeatureConstants.Feature_Accounts_DebitVoucherAdd,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_DebitVoucherEdit,
                    Name = FeatureConstants.Feature_Accounts_DebitVoucherEdit,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_DebitVoucherDelete,
                    Name = FeatureConstants.Feature_Accounts_DebitVoucherDelete,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_JournalVoucher,
                    Name = FeatureConstants.Feature_Accounts_JournalVoucher,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_JournalVoucherAdd,
                    Name = FeatureConstants.Feature_Accounts_JournalVoucherAdd,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_JournalVoucherEdit,
                    Name = FeatureConstants.Feature_Accounts_JournalVoucherEdit,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Accounts_JournalVoucherDelete,
                    Name = FeatureConstants.Feature_Accounts_JournalVoucherDelete,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Company_MenuGroup,
                    Name = FeatureConstants.Feature_Company_MenuGroup,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Company_Company,
                    Name = FeatureConstants.Feature_Company_Company,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Company_CompanyAdd,
                    Name = FeatureConstants.Feature_Company_CompanyAdd,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Company_CompanyEdit,
                    Name = FeatureConstants.Feature_Company_CompanyEdit,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Company_CompanyDelete,
                    Name = FeatureConstants.Feature_Company_CompanyDelete,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Company_Branch,
                    Name = FeatureConstants.Feature_Company_Branch,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Company_BranchAdd,
                    Name = FeatureConstants.Feature_Company_BranchAdd,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Company_BranchEdit,
                    Name = FeatureConstants.Feature_Company_BranchEdit,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Company_BranchDelete,
                    Name = FeatureConstants.Feature_Company_BranchDelete,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Inventory_MenuGroup,
                    Name = FeatureConstants.Feature_Inventory_MenuGroup,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Inventory_UnitOfMeasurement,
                    Name = FeatureConstants.Feature_Inventory_UnitOfMeasurement,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Inventory_UnitOfMeasurementAdd,
                    Name = FeatureConstants.Feature_Inventory_UnitOfMeasurementAdd,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Inventory_UnitOfMeasurementEdit,
                    Name = FeatureConstants.Feature_Inventory_UnitOfMeasurementEdit,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Inventory_UnitOfMeasurementDelete,
                    Name = FeatureConstants.Feature_Inventory_UnitOfMeasurementDelete,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Inventory_ProductCategory,
                    Name = FeatureConstants.Feature_Inventory_ProductCategory,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Inventory_ProductCategoryAdd,
                    Name = FeatureConstants.Feature_Inventory_ProductCategoryAdd,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Inventory_ProductCategoryEdit,
                    Name = FeatureConstants.Feature_Inventory_ProductCategoryEdit,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Inventory_ProductCategoryDelete,
                    Name = FeatureConstants.Feature_Inventory_ProductCategoryDelete,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Inventory_ProductBrand,
                    Name = FeatureConstants.Feature_Inventory_ProductBrand,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Inventory_ProductBrandAdd,
                    Name = FeatureConstants.Feature_Inventory_ProductBrandAdd,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Inventory_ProductBrandEdit,
                    Name = FeatureConstants.Feature_Inventory_ProductBrandEdit,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Inventory_ProductBrandDelete,
                    Name = FeatureConstants.Feature_Inventory_ProductBrandDelete,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Inventory_Product,
                    Name = FeatureConstants.Feature_Inventory_Product,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Inventory_ProductAdd,
                    Name = FeatureConstants.Feature_Inventory_ProductAdd,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Inventory_ProductEdit,
                    Name = FeatureConstants.Feature_Inventory_ProductEdit,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Inventory_ProductDelete,
                    Name = FeatureConstants.Feature_Inventory_ProductDelete,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Purchase_MenuGroup,
                    Name = FeatureConstants.Feature_Purchase_MenuGroup,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Purchase_Warehouse,
                    Name = FeatureConstants.Feature_Purchase_Warehouse,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Purchase_WarehouseAdd,
                    Name = FeatureConstants.Feature_Purchase_WarehouseAdd,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Purchase_WarehouseEdit,
                    Name = FeatureConstants.Feature_Purchase_WarehouseEdit,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Purchase_WarehouseDelete,
                    Name = FeatureConstants.Feature_Purchase_WarehouseDelete,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Purchase_Supplier,
                    Name = FeatureConstants.Feature_Purchase_Supplier,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Purchase_SupplierAdd,
                    Name = FeatureConstants.Feature_Purchase_SupplierAdd,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Purchase_SupplierEdit,
                    Name = FeatureConstants.Feature_Purchase_SupplierEdit,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Purchase_SupplierDelete,
                    Name = FeatureConstants.Feature_Purchase_SupplierDelete,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Purchase_PurchaseOrder,
                    Name = FeatureConstants.Feature_Purchase_PurchaseOrder,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Purchase_PurchaseOrderAdd,
                    Name = FeatureConstants.Feature_Purchase_PurchaseOrderAdd,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Purchase_PurchaseOrderEdit,
                    Name = FeatureConstants.Feature_Purchase_PurchaseOrderEdit,
                },
                new()
                {
                    Id = FeatureConstants.Feature_Purchase_PurchaseOrderDelete,
                    Name = FeatureConstants.Feature_Purchase_PurchaseOrderDelete,
                },
                new()
{
    Id = FeatureConstants.Feature_SalesOrder_MenuGroup,
    Name = FeatureConstants.Feature_SalesOrder_MenuGroup,
},

new()
{
    Id = FeatureConstants.Feature_SalesOrder_ProductSales,
    Name = FeatureConstants.Feature_SalesOrder_ProductSales,
},
new()
{
    Id = FeatureConstants.Feature_SalesOrder_ProductSalesAdd,
    Name = FeatureConstants.Feature_SalesOrder_ProductSalesAdd,
},
new()
{
    Id = FeatureConstants.Feature_SalesOrder_ProductSalesEdit,
    Name = FeatureConstants.Feature_SalesOrder_ProductSalesEdit,
},
new()
{
    Id = FeatureConstants.Feature_SalesOrder_ProductSalesDelete,
    Name = FeatureConstants.Feature_SalesOrder_ProductSalesDelete,
},

new()
{
    Id = FeatureConstants.Feature_SalesOrder_ProductReturn,
    Name = FeatureConstants.Feature_SalesOrder_ProductReturn,
},
new()
{
    Id = FeatureConstants.Feature_SalesOrder_ProductReturnAdd,
    Name = FeatureConstants.Feature_SalesOrder_ProductReturnAdd,
},
new()
{
    Id = FeatureConstants.Feature_SalesOrder_ProductReturnEdit,
    Name = FeatureConstants.Feature_SalesOrder_ProductReturnEdit,
},
new()
{
    Id = FeatureConstants.Feature_SalesOrder_ProductReturnDelete,
    Name = FeatureConstants.Feature_SalesOrder_ProductReturnDelete,
},
new()
{
    Id = FeatureConstants.Feature_HRM_MenuGroup,
    Name = FeatureConstants.Feature_HRM_MenuGroup,
},

new()
{
    Id = FeatureConstants.Feature_HRM_Department,
    Name = FeatureConstants.Feature_HRM_Department,
},
new()
{
    Id = FeatureConstants.Feature_HRM_DepartmentAdd,
    Name = FeatureConstants.Feature_HRM_DepartmentAdd,
},
new()
{
    Id = FeatureConstants.Feature_HRM_DepartmentEdit,
    Name = FeatureConstants.Feature_HRM_DepartmentEdit,
},
new()
{
    Id = FeatureConstants.Feature_HRM_DepartmentDelete,
    Name = FeatureConstants.Feature_HRM_DepartmentDelete,
},

new()
{
    Id = FeatureConstants.Feature_HRM_Designation,
    Name = FeatureConstants.Feature_HRM_Designation,
},
new()
{
    Id = FeatureConstants.Feature_HRM_DesignationAdd,
    Name = FeatureConstants.Feature_HRM_DesignationAdd,
},
new()
{
    Id = FeatureConstants.Feature_HRM_DesignationEdit,
    Name = FeatureConstants.Feature_HRM_DesignationEdit,
},
new()
{
    Id = FeatureConstants.Feature_HRM_DesignationDelete,
    Name = FeatureConstants.Feature_HRM_DesignationDelete,
},

new()
{
    Id = FeatureConstants.Feature_HRM_Employee,
    Name = FeatureConstants.Feature_HRM_Employee,
},
new()
{
    Id = FeatureConstants.Feature_HRM_EmployeeAdd,
    Name = FeatureConstants.Feature_HRM_EmployeeAdd,
},
new()
{
    Id = FeatureConstants.Feature_HRM_EmployeeEdit,
    Name = FeatureConstants.Feature_HRM_EmployeeEdit,
},
new()
{
    Id = FeatureConstants.Feature_HRM_EmployeeDelete,
    Name = FeatureConstants.Feature_HRM_EmployeeDelete,
},
new()
{
    Id = FeatureConstants.Feature_CRM_MenuGroup,
    Name = FeatureConstants.Feature_CRM_MenuGroup,
},

new()
{
    Id = FeatureConstants.Feature_CRM_CustomerCategory,
    Name = FeatureConstants.Feature_CRM_CustomerCategory,
},
new()
{
    Id = FeatureConstants.Feature_CRM_CustomerCategoryAdd,
    Name = FeatureConstants.Feature_CRM_CustomerCategoryAdd,
},
new()
{
    Id = FeatureConstants.Feature_CRM_CustomerCategoryEdit,
    Name = FeatureConstants.Feature_CRM_CustomerCategoryEdit,
},
new()
{
    Id = FeatureConstants.Feature_CRM_CustomerCategoryDelete,
    Name = FeatureConstants.Feature_CRM_CustomerCategoryDelete,
},

new()
{
    Id = FeatureConstants.Feature_CRM_Customer,
    Name = FeatureConstants.Feature_CRM_Customer,
},
new()
{
    Id = FeatureConstants.Feature_CRM_CustomerAdd,
    Name = FeatureConstants.Feature_CRM_CustomerAdd,
},
new()
{
    Id = FeatureConstants.Feature_CRM_CustomerEdit,
    Name = FeatureConstants.Feature_CRM_CustomerEdit,
},
new()
{
    Id = FeatureConstants.Feature_CRM_CustomerDelete,
    Name = FeatureConstants.Feature_CRM_CustomerDelete,
},

            ];

            return features;
        }
    }

    public static List<FeatureModuleMap> FeatureModuleMaps
    {
        get
        {
            List<FeatureModuleMap> moduleFeatures =
            [
                new()
                {
                    FeatureId = FeatureConstants.Feature_Dashboard_MenuGroup,
                    ModuleId = ModuleConstants.Module_Dashboard_MenuGroup,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Dashboard,
                    ModuleId = ModuleConstants.Module_Dashboard,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_MenuGroup,
                    ModuleId = ModuleConstants.Module_UserManagement_MenuGroup,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_Organization,
                    ModuleId = ModuleConstants.Module_UserManagement_Organization,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_OrganizationAdd,
                    ModuleId = ModuleConstants.Module_UserManagement_Organization,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_OrganizationEdit,
                    ModuleId = ModuleConstants.Module_UserManagement_Organization,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_OrganizationDelete,
                    ModuleId = ModuleConstants.Module_UserManagement_Organization,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_OrganizationAdd,
                    ModuleId = ModuleConstants.Module_UserManagement_OrganizationAdd,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_OrganizationEdit,
                    ModuleId = ModuleConstants.Module_UserManagement_OrganizationEdit,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_OrganizationSetting,
                    ModuleId = ModuleConstants.Module_UserManagement_OrganizationSetting,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_OrganizationSettingAdd,
                    ModuleId = ModuleConstants.Module_UserManagement_OrganizationSetting,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_User,
                    ModuleId = ModuleConstants.Module_UserManagement_User,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_UserAdd,
                    ModuleId = ModuleConstants.Module_UserManagement_User,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_UserEdit,
                    ModuleId = ModuleConstants.Module_UserManagement_User,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_UserDelete,
                    ModuleId = ModuleConstants.Module_UserManagement_User,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_UserAdd,
                    ModuleId = ModuleConstants.Module_UserManagement_UserAdd,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_UserEdit,
                    ModuleId = ModuleConstants.Module_UserManagement_UserEdit,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_Role,
                    ModuleId = ModuleConstants.Module_UserManagement_Role,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_RoleAdd,
                    ModuleId = ModuleConstants.Module_UserManagement_Role,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_RoleEdit,
                    ModuleId = ModuleConstants.Module_UserManagement_Role,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_RoleDelete,
                    ModuleId = ModuleConstants.Module_UserManagement_Role,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_RoleAdd,
                    ModuleId = ModuleConstants.Module_UserManagement_RoleAdd,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_RoleEdit,
                    ModuleId = ModuleConstants.Module_UserManagement_RoleEdit,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_MenuGroup,
                    ModuleId = ModuleConstants.Module_Accounts_MenuGroup,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_FinancialYear,
                    ModuleId = ModuleConstants.Module_Accounts_FinancialYear,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_FinancialYearAdd,
                    ModuleId = ModuleConstants.Module_Accounts_FinancialYear,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_FinancialYearEdit,
                    ModuleId = ModuleConstants.Module_Accounts_FinancialYear,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_FinancialYearDelete,
                    ModuleId = ModuleConstants.Module_Accounts_FinancialYear,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_FinancialYearAdd,
                    ModuleId = ModuleConstants.Module_Accounts_FinancialYearAdd,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_FinancialYearEdit,
                    ModuleId = ModuleConstants.Module_Accounts_FinancialYearEdit,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_AccountHead,
                    ModuleId = ModuleConstants.Module_Accounts_AccountHead,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_AccountHeadAdd,
                    ModuleId = ModuleConstants.Module_Accounts_AccountHead,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_AccountHeadEdit,
                    ModuleId = ModuleConstants.Module_Accounts_AccountHead,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_AccountHeadDelete,
                    ModuleId = ModuleConstants.Module_Accounts_AccountHead,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_AccountHeadAdd,
                    ModuleId = ModuleConstants.Module_Accounts_AccountHeadAdd,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_AccountHeadEdit,
                    ModuleId = ModuleConstants.Module_Accounts_AccountHeadEdit,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_AccountSubHead,
                    ModuleId = ModuleConstants.Module_Accounts_AccountSubHead,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_AccountSubHeadAdd,
                    ModuleId = ModuleConstants.Module_Accounts_AccountSubHead,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_AccountSubHeadEdit,
                    ModuleId = ModuleConstants.Module_Accounts_AccountSubHead,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_AccountSubHeadDelete,
                    ModuleId = ModuleConstants.Module_Accounts_AccountSubHead,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_AccountSubHeadAdd,
                    ModuleId = ModuleConstants.Module_Accounts_AccountSubHeadAdd,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_AccountSubHeadEdit,
                    ModuleId = ModuleConstants.Module_Accounts_AccountSubHeadEdit,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_TransactionHead,
                    ModuleId = ModuleConstants.Module_Accounts_TransactionHead,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_TransactionHeadAdd,
                    ModuleId = ModuleConstants.Module_Accounts_TransactionHead,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_TransactionHeadEdit,
                    ModuleId = ModuleConstants.Module_Accounts_TransactionHead,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_TransactionHeadDelete,
                    ModuleId = ModuleConstants.Module_Accounts_TransactionHead,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_TransactionHeadAdd,
                    ModuleId = ModuleConstants.Module_Accounts_TransactionHeadAdd,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_TransactionHeadEdit,
                    ModuleId = ModuleConstants.Module_Accounts_TransactionHeadEdit,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_Voucher_MenuGroup,
                    ModuleId = ModuleConstants.Module_Accounts_Voucher_MenuGroup,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_CreditVoucher,
                    ModuleId = ModuleConstants.Module_Accounts_CreditVoucher,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_CreditVoucherAdd,
                    ModuleId = ModuleConstants.Module_Accounts_CreditVoucher,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_CreditVoucherEdit,
                    ModuleId = ModuleConstants.Module_Accounts_CreditVoucher,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_CreditVoucherDelete,
                    ModuleId = ModuleConstants.Module_Accounts_CreditVoucher,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_CreditVoucherAdd,
                    ModuleId = ModuleConstants.Module_Accounts_CreditVoucherAdd,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_CreditVoucherEdit,
                    ModuleId = ModuleConstants.Module_Accounts_CreditVoucherEdit,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_DebitVoucher,
                    ModuleId = ModuleConstants.Module_Accounts_DebitVoucher,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_DebitVoucherAdd,
                    ModuleId = ModuleConstants.Module_Accounts_DebitVoucher,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_DebitVoucherEdit,
                    ModuleId = ModuleConstants.Module_Accounts_DebitVoucher,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_DebitVoucherDelete,
                    ModuleId = ModuleConstants.Module_Accounts_DebitVoucher,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_DebitVoucherAdd,
                    ModuleId = ModuleConstants.Module_Accounts_DebitVoucherAdd,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_DebitVoucherEdit,
                    ModuleId = ModuleConstants.Module_Accounts_DebitVoucherEdit,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_JournalVoucher,
                    ModuleId = ModuleConstants.Module_Accounts_JournalVoucher,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_JournalVoucherAdd,
                    ModuleId = ModuleConstants.Module_Accounts_JournalVoucher,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_JournalVoucherEdit,
                    ModuleId = ModuleConstants.Module_Accounts_JournalVoucher,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_JournalVoucherDelete,
                    ModuleId = ModuleConstants.Module_Accounts_JournalVoucher,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_JournalVoucherAdd,
                    ModuleId = ModuleConstants.Module_Accounts_JournalVoucherAdd,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_JournalVoucherEdit,
                    ModuleId = ModuleConstants.Module_Accounts_JournalVoucherEdit,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Company_MenuGroup,
                    ModuleId = ModuleConstants.Module_Company_MenuGroup,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Company_Company,
                    ModuleId = ModuleConstants.Module_Company_Company,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Company_CompanyAdd,
                    ModuleId = ModuleConstants.Module_Company_Company,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Company_CompanyEdit,
                    ModuleId = ModuleConstants.Module_Company_Company,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Company_CompanyDelete,
                    ModuleId = ModuleConstants.Module_Company_Company,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Company_CompanyAdd,
                    ModuleId = ModuleConstants.Module_Company_CompanyAdd,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Company_CompanyEdit,
                    ModuleId = ModuleConstants.Module_Company_CompanyEdit,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Company_Branch,
                    ModuleId = ModuleConstants.Module_Company_Branch,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Company_BranchAdd,
                    ModuleId = ModuleConstants.Module_Company_Branch,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Company_BranchEdit,
                    ModuleId = ModuleConstants.Module_Company_Branch,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Company_BranchDelete,
                    ModuleId = ModuleConstants.Module_Company_Branch,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Company_BranchAdd,
                    ModuleId = ModuleConstants.Module_Company_BranchAdd,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Company_BranchEdit,
                    ModuleId = ModuleConstants.Module_Company_BranchEdit,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Inventory_MenuGroup,
                    ModuleId = ModuleConstants.Module_Inventory_MenuGroup,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Inventory_UnitOfMeasurement,
                    ModuleId = ModuleConstants.Module_Inventory_UnitOfMeasurement,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Inventory_UnitOfMeasurementAdd,
                    ModuleId = ModuleConstants.Module_Inventory_UnitOfMeasurement,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Inventory_UnitOfMeasurementEdit,
                    ModuleId = ModuleConstants.Module_Inventory_UnitOfMeasurement,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Inventory_UnitOfMeasurementDelete,
                    ModuleId = ModuleConstants.Module_Inventory_UnitOfMeasurement,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Inventory_UnitOfMeasurementAdd,
                    ModuleId = ModuleConstants.Module_Inventory_UnitOfMeasurementAdd,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Inventory_UnitOfMeasurementEdit,
                    ModuleId = ModuleConstants.Module_Inventory_UnitOfMeasurementEdit,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Inventory_ProductCategory,
                    ModuleId = ModuleConstants.Module_Inventory_ProductCategory,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Inventory_ProductCategoryAdd,
                    ModuleId = ModuleConstants.Module_Inventory_ProductCategory,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Inventory_ProductCategoryEdit,
                    ModuleId = ModuleConstants.Module_Inventory_ProductCategory,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Inventory_ProductCategoryDelete,
                    ModuleId = ModuleConstants.Module_Inventory_ProductCategory,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Inventory_ProductCategoryAdd,
                    ModuleId = ModuleConstants.Module_Inventory_ProductCategoryAdd,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Inventory_ProductCategoryEdit,
                    ModuleId = ModuleConstants.Module_Inventory_ProductCategoryEdit,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Inventory_ProductBrand,
                    ModuleId = ModuleConstants.Module_Inventory_ProductBrand,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Inventory_ProductBrandAdd,
                    ModuleId = ModuleConstants.Module_Inventory_ProductBrand,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Inventory_ProductBrandEdit,
                    ModuleId = ModuleConstants.Module_Inventory_ProductBrand,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Inventory_ProductBrandDelete,
                    ModuleId = ModuleConstants.Module_Inventory_ProductBrand,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Inventory_ProductBrandAdd,
                    ModuleId = ModuleConstants.Module_Inventory_ProductBrandAdd,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Inventory_ProductBrandEdit,
                    ModuleId = ModuleConstants.Module_Inventory_ProductBrandEdit,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Inventory_Product,
                    ModuleId = ModuleConstants.Module_Inventory_Product,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Inventory_ProductAdd,
                    ModuleId = ModuleConstants.Module_Inventory_Product,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Inventory_ProductEdit,
                    ModuleId = ModuleConstants.Module_Inventory_Product,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Inventory_ProductDelete,
                    ModuleId = ModuleConstants.Module_Inventory_Product,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Inventory_ProductAdd,
                    ModuleId = ModuleConstants.Module_Inventory_ProductAdd,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Inventory_ProductEdit,
                    ModuleId = ModuleConstants.Module_Inventory_ProductEdit,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Purchase_Supplier,
                    ModuleId = ModuleConstants.Module_Purchase_Supplier,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Purchase_SupplierAdd,
                    ModuleId = ModuleConstants.Module_Purchase_Supplier,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Purchase_SupplierEdit,
                    ModuleId = ModuleConstants.Module_Purchase_Supplier,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Purchase_SupplierDelete,
                    ModuleId = ModuleConstants.Module_Purchase_Supplier,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Purchase_SupplierAdd,
                    ModuleId = ModuleConstants.Module_Purchase_SupplierAdd,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Purchase_SupplierEdit,
                    ModuleId = ModuleConstants.Module_Purchase_SupplierEdit,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Purchase_Warehouse,
                    ModuleId = ModuleConstants.Module_Purchase_Warehouse,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Purchase_WarehouseAdd,
                    ModuleId = ModuleConstants.Module_Purchase_Warehouse,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Purchase_WarehouseEdit,
                    ModuleId = ModuleConstants.Module_Purchase_Warehouse,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Purchase_WarehouseDelete,
                    ModuleId = ModuleConstants.Module_Purchase_Warehouse,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Purchase_WarehouseAdd,
                    ModuleId = ModuleConstants.Module_Purchase_WarehouseAdd,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Purchase_WarehouseEdit,
                    ModuleId = ModuleConstants.Module_Purchase_WarehouseEdit,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Purchase_PurchaseOrder,
                    ModuleId = ModuleConstants.Module_Purchase_ProductPurchase,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Purchase_PurchaseOrderAdd,
                    ModuleId = ModuleConstants.Module_Purchase_ProductPurchase,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Purchase_PurchaseOrderEdit,
                    ModuleId = ModuleConstants.Module_Purchase_ProductPurchase,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Purchase_PurchaseOrderDelete,
                    ModuleId = ModuleConstants.Module_Purchase_ProductPurchase,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Purchase_PurchaseOrderAdd,
                    ModuleId = ModuleConstants.Module_Purchase_ProductPurchaseAdd,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Purchase_PurchaseOrderEdit,
                    ModuleId = ModuleConstants.Module_Purchase_ProductPurchaseEdit,
                },
                new()
{
    FeatureId = FeatureConstants.Feature_SalesOrder_ProductSales,
    ModuleId = ModuleConstants.Module_Sales_ProductSales,
},
new()
{
    FeatureId = FeatureConstants.Feature_SalesOrder_ProductSalesAdd,
    ModuleId = ModuleConstants.Module_Sales_ProductSales,
},
new()
{
    FeatureId = FeatureConstants.Feature_SalesOrder_ProductSalesEdit,
    ModuleId = ModuleConstants.Module_Sales_ProductSales,
},
new()
{
    FeatureId = FeatureConstants.Feature_SalesOrder_ProductSalesDelete,
    ModuleId = ModuleConstants.Module_Sales_ProductSales,
},
new()
{
    FeatureId = FeatureConstants.Feature_SalesOrder_ProductSalesAdd,
    ModuleId = ModuleConstants.Module_Sales_ProductSalesAdd,
},
new()
{
    FeatureId = FeatureConstants.Feature_SalesOrder_ProductSalesEdit,
    ModuleId = ModuleConstants.Module_Sales_ProductSalesEdit,
},

new()
{
    FeatureId = FeatureConstants.Feature_SalesOrder_ProductReturn,
    ModuleId = ModuleConstants.Module_Sales_SalesReturn,
},
new()
{
    FeatureId = FeatureConstants.Feature_SalesOrder_ProductReturnAdd,
    ModuleId = ModuleConstants.Module_Sales_SalesReturn,
},
new()
{
    FeatureId = FeatureConstants.Feature_SalesOrder_ProductReturnEdit,
    ModuleId = ModuleConstants.Module_Sales_SalesReturn,
},
new()
{
    FeatureId = FeatureConstants.Feature_SalesOrder_ProductReturnDelete,
    ModuleId = ModuleConstants.Module_Sales_SalesReturn,
},
new()
{
    FeatureId = FeatureConstants.Feature_SalesOrder_ProductReturnAdd,
    ModuleId = ModuleConstants.Module_Sales_SalesReturnAdd,
},
new()
{
    FeatureId = FeatureConstants.Feature_SalesOrder_ProductReturnEdit,
    ModuleId = ModuleConstants.Module_Sales_SalesReturnEdit,
},
new()
{
    FeatureId = FeatureConstants.Feature_HRM_Department,
    ModuleId = ModuleConstants.Module_HRM_Department,
},
new()
{
    FeatureId = FeatureConstants.Feature_HRM_DepartmentAdd,
    ModuleId = ModuleConstants.Module_HRM_Department,
},
new()
{
    FeatureId = FeatureConstants.Feature_HRM_DepartmentEdit,
    ModuleId = ModuleConstants.Module_HRM_Department,
},
new()
{
    FeatureId = FeatureConstants.Feature_HRM_DepartmentDelete,
    ModuleId = ModuleConstants.Module_HRM_Department,
},
new()
{
    FeatureId = FeatureConstants.Feature_HRM_DepartmentAdd,
    ModuleId = ModuleConstants.Module_HRM_DepartmentAdd,
},
new()
{
    FeatureId = FeatureConstants.Feature_HRM_DepartmentEdit,
    ModuleId = ModuleConstants.Module_HRM_DepartmentEdit,
},

new()
{
    FeatureId = FeatureConstants.Feature_HRM_Designation,
    ModuleId = ModuleConstants.Module_HRM_Designation,
},
new()
{
    FeatureId = FeatureConstants.Feature_HRM_DesignationAdd,
    ModuleId = ModuleConstants.Module_HRM_Designation,
},
new()
{
    FeatureId = FeatureConstants.Feature_HRM_DesignationEdit,
    ModuleId = ModuleConstants.Module_HRM_Designation,
},
new()
{
    FeatureId = FeatureConstants.Feature_HRM_DesignationDelete,
    ModuleId = ModuleConstants.Module_HRM_Designation,
},
new()
{
    FeatureId = FeatureConstants.Feature_HRM_DesignationAdd,
    ModuleId = ModuleConstants.Module_HRM_DesignationAdd,
},
new()
{
    FeatureId = FeatureConstants.Feature_HRM_DesignationEdit,
    ModuleId = ModuleConstants.Module_HRM_DesignationEdit,
},

new()
{
    FeatureId = FeatureConstants.Feature_HRM_Employee,
    ModuleId = ModuleConstants.Module_HRM_Employee,
},
new()
{
    FeatureId = FeatureConstants.Feature_HRM_EmployeeAdd,
    ModuleId = ModuleConstants.Module_HRM_Employee,
},
new()
{
    FeatureId = FeatureConstants.Feature_HRM_EmployeeEdit,
    ModuleId = ModuleConstants.Module_HRM_Employee,
},
new()
{
    FeatureId = FeatureConstants.Feature_HRM_EmployeeDelete,
    ModuleId = ModuleConstants.Module_HRM_Employee,
},
new()
{
    FeatureId = FeatureConstants.Feature_HRM_EmployeeAdd,
    ModuleId = ModuleConstants.Module_HRM_EmployeeAdd,
},
new()
{
    FeatureId = FeatureConstants.Feature_HRM_EmployeeEdit,
    ModuleId = ModuleConstants.Module_HRM_EmployeeEdit,
},
new()
{
    FeatureId = FeatureConstants.Feature_CRM_CustomerCategory,
    ModuleId = ModuleConstants.Module_CRM_CustomerCategory,
},
new()
{
    FeatureId = FeatureConstants.Feature_CRM_CustomerCategoryAdd,
    ModuleId = ModuleConstants.Module_CRM_CustomerCategory,
},
new()
{
    FeatureId = FeatureConstants.Feature_CRM_CustomerCategoryEdit,
    ModuleId = ModuleConstants.Module_CRM_CustomerCategory,
},
new()
{
    FeatureId = FeatureConstants.Feature_CRM_CustomerCategoryDelete,
    ModuleId = ModuleConstants.Module_CRM_CustomerCategory,
},
new()
{
    FeatureId = FeatureConstants.Feature_CRM_CustomerCategoryAdd,
    ModuleId = ModuleConstants.Module_CRM_CustomerCategoryAdd,
},
new()
{
    FeatureId = FeatureConstants.Feature_CRM_CustomerCategoryEdit,
    ModuleId = ModuleConstants.Module_CRM_CustomerCategoryEdit,
},

new()
{
    FeatureId = FeatureConstants.Feature_CRM_Customer,
    ModuleId = ModuleConstants.Module_CRM_Customer,
},
new()
{
    FeatureId = FeatureConstants.Feature_CRM_CustomerAdd,
    ModuleId = ModuleConstants.Module_CRM_Customer,
},
new()
{
    FeatureId = FeatureConstants.Feature_CRM_CustomerEdit,
    ModuleId = ModuleConstants.Module_CRM_Customer,
},
new()
{
    FeatureId = FeatureConstants.Feature_CRM_CustomerDelete,
    ModuleId = ModuleConstants.Module_CRM_Customer,
},
new()
{
    FeatureId = FeatureConstants.Feature_CRM_CustomerAdd,
    ModuleId = ModuleConstants.Module_CRM_CustomerAdd,
},
new()
{
    FeatureId = FeatureConstants.Feature_CRM_CustomerEdit,
    ModuleId = ModuleConstants.Module_CRM_CustomerEdit,
},


            ];

            return moduleFeatures;
        }
    }

    public static List<FeatureEndpointMap> FeatureEndpointMaps
    {
        get
        {
            List<FeatureEndpointMap> featureEndpointMaps =
            [
                new()
                {
                    FeatureId = FeatureConstants.Feature_Dashboard,
                    Controller = "Dashboard",
                    Action = "get",
                    ResourcePath = "dashboard/get",
                },
            ];

            return featureEndpointMaps;
        }
    }

    public static List<OrganizationFeatureMap> OrganizationFeatureMaps
    {
        get
        {
            List<OrganizationFeatureMap> organizationFeatureMaps =
            [
                #region FriendsZone

                new()
                {
                    FeatureId = FeatureConstants.Feature_Dashboard_MenuGroup,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Dashboard,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_MenuGroup,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_User,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_User,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_UserAdd,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_UserEdit,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_UserDelete,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_Role,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_RoleAdd,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_RoleEdit,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_RoleDelete,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_MenuGroup,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_FinancialYear,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_FinancialYearAdd,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_FinancialYearEdit,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_FinancialYearDelete,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_AccountHead,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_AccountHeadAdd,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_AccountHeadEdit,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_AccountHeadDelete,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_AccountSubHead,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_AccountSubHeadAdd,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_AccountSubHeadEdit,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_AccountSubHeadDelete,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_TransactionHead,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_TransactionHeadAdd,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_TransactionHeadEdit,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_TransactionHeadDelete,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_FeeParticulars,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_FeeParticularsAdd,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_FeeParticularsEdit,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_FeeParticularsDelete,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_FeesBook,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_FeesBookAdd,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_FeesBookEdit,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_FeesBookDelete,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_Voucher_MenuGroup,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_CreditVoucher,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_CreditVoucherAdd,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_CreditVoucherEdit,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_CreditVoucherDelete,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_DebitVoucher,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_DebitVoucherAdd,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_DebitVoucherEdit,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_DebitVoucherDelete,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_JournalVoucher,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_JournalVoucherAdd,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_JournalVoucherEdit,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_JournalVoucherDelete,
                    OrganizationId = SeedDataConstants.Organization_ID_FriendsZone,
                },
                #endregion
            ];

            return organizationFeatureMaps;
        }
    }

    public static List<FeatureRoleMap> FeatureRoleMaps
    {
        get
        {
            List<FeatureRoleMap> featureRoleMaps =
            [
                #region FriendZone

                #region Admin

                new()
                {
                    FeatureId = FeatureConstants.Feature_Dashboard_MenuGroup,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Dashboard,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_MenuGroup,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_User,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_User,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_UserAdd,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_UserEdit,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_UserDelete,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_Role,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_RoleAdd,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_RoleEdit,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_UserManagement_RoleDelete,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_MenuGroup,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_FinancialYear,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_FinancialYearAdd,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_FinancialYearEdit,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_FinancialYearDelete,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_AccountHead,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_AccountHeadAdd,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_AccountHeadEdit,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_AccountHeadDelete,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_AccountSubHead,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_AccountSubHeadAdd,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_AccountSubHeadEdit,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_AccountSubHeadDelete,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_TransactionHead,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_TransactionHeadAdd,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_TransactionHeadEdit,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_TransactionHeadDelete,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_FeeParticulars,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_FeeParticularsAdd,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_FeeParticularsEdit,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_FeeParticularsDelete,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_FeesBook,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_FeesBookAdd,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_FeesBookEdit,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_FeesBookDelete,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_Voucher_MenuGroup,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_CreditVoucher,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_CreditVoucherAdd,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_CreditVoucherEdit,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_CreditVoucherDelete,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_DebitVoucher,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_DebitVoucherAdd,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_DebitVoucherEdit,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_DebitVoucherDelete,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_JournalVoucher,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_JournalVoucherAdd,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_JournalVoucherEdit,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                new()
                {
                    FeatureId = FeatureConstants.Feature_Accounts_JournalVoucherDelete,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_Admin,
                },
                #endregion

                #region User

                new()
                {
                    FeatureId = FeatureConstants.Feature_Dashboard,
                    RoleId = SeedDataConstants.RoleId_FriendsZone_User,
                },
                #endregion

                #endregion
            ];

            return featureRoleMaps;
        }
    }

    #endregion
}
