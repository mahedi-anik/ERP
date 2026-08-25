namespace Base.Shared.Constants;

public static class SeedDataConstants
{
    public static readonly DateTime SystemStartDate = new DateTime(
        2024,
        7,
        1,
        0,
        0,
        0,
        DateTimeKind.Utc
    );

    public static readonly string Organization_ID_SuperOrganization = "super-organization";
    public static readonly string Organization_ID_FriendsZone =
        "15af6262-6c61-458d-bf97-1fdc126929a8";

    public static readonly string Organization_Settings_ID_FriendsZone =
        "1073e832-cf9b-4422-bf7f-0ddf8875dbaa";

    public static readonly string Organization_PaymentRule1_FriendsZone =
        "14f91d2b-edc2-49e9-ac2c-a2503728c076";
    public static readonly string Organization_PaymentRule2_FriendsZone =
        "49ed75a8-afd3-45c3-bf34-f7a6b42e3a47";

    public static readonly string UserId_SuperAdmin = "a23ca0fb-b814-420e-927e-3a57e84d4eb4";
    public static readonly string UserId_FriendsZone_Admin = "b9095060-2867-49f9-ae58-e868a7843603";
    public static readonly string UserId_FriendsZone_User = "c7c72adf-e0e7-4e8b-9d05-86674ad81584";

    public static readonly string RoleId_FriendsZone_Admin = "1e4f853f-f596-4dc2-bf72-3f58c79a401f";
    public static readonly string RoleId_FriendsZone_User = "5bcf8a34-4afb-4ac1-8e34-2cf5ebf44041";

    public static readonly string ActionGroup_UserRole = "e1f3b1a4-2f4e-4d2b-8c8e-3f4d5a6b7c8d";
    public static readonly string ActionGroup_AdminRole = "f8e7d6c5-b4a3-2b1c-0d9e-8f7a6b5c4d3e";

    public static readonly string HierarchyNode_Admin = "Admin";
    public static readonly string HierarchyNode_User = "User";

    public static readonly string ApprovalHierarchy_AdminGroup1 =
        "c879227d-287a-48db-a720-60121fabd1e3";
    public static readonly string ApprovalHierarchy_AdminGroup2 =
        "136ea835-32c7-4ebc-a470-ffd5a17e4f59";
    public static readonly string ApprovalHierarchy_AdminGroup3 =
        "a4b72655-632a-40a1-be08-5d58d7410e8c";
    public static readonly string ApprovalHierarchy_UserGroup1 =
        "8d492eb9-7d90-40f8-a31e-ccc057551a84";
    public static readonly string ApprovalHierarchy_UserGroup2 =
        "1dc05e5b-7610-4259-a458-efa91f50d872";
    public static readonly string ApprovalHierarchy_UserGroup3 =
        "54606759-7630-48fe-b12d-2571ef98fb5e";

    public static readonly string IdGenschemeId_MemberCode = "d091e54d-b4ad-4ded-adb7-9400f1a89333";
    public static readonly string IdGenschemeId_AccountNumber =
        "ba41f06c-3df3-4c8c-b319-78a094213632";
    public static readonly string IdGenschemeId_3 = "4865f634-093d-41ad-85fe-72a6f80b7384";
    public static readonly string IdGenschemeId_Purchase = "4895f614-093d-41ad-85fe-72a6f80b7384";
    public static readonly string IdGenschemeId_Sales = "4825f634-053d-41ad-85fe-72a6f80b7389";
    public static readonly string IdGenschemeId_Return = "2865f634-097d-41ad-85fe-72a6f80b7354";

    public static readonly string AccountHead_Asset = "3a650e6f-643c-4ce1-960c-f475ed57b462";
    public static readonly string AccountHead_Income = "c06f8676-d30b-40a8-a2ff-78cec0bcc17f";
    public static readonly string AccountHead_Liability = "85b2cbea-aa9f-4411-9c18-0a4a811d8b89";
    public static readonly string AccountHead_Expenditure = "0786511b-2032-4082-959d-1e11d9f240f6";

    public static readonly string AccountSubHead_FixedAsset =
        "bdaad283-c388-45af-95ca-60606a4c19c0";
    public static readonly string AccountSubHeadTypeId_CurrentAsset =
        "0ffb7118-c11f-4e7d-bc4d-b218b73bbfae";
    public static readonly string AccountSubHeadTypeId_Revenue =
        "e502d7dc-ed1f-43a8-bcf6-ad55d0605dd4";
    public static readonly string AccountSubHeadTypeId_Non_Operating_Income =
        "b74edf09-f843-4b3f-85eb-d5f7085dc68c";
    public static readonly string AccountSubHeadTypeId_Penalty_Income =
        "6aaf5ab6-80ca-4e3a-9650-3ce7f7cab17b";
    public static readonly string AccountSubHeadTypeId_Current_Liabilities =
        "f5b4a023-73a3-4b19-9528-cfb714b71825";
    public static readonly string AccountSubHeadTypeId_Non_current_liabilities =
        "973631c2-638f-493c-9d19-ddb829d908e1";
    public static readonly string AccountSubHeadTypeId_Customer_Deposit_Liabilities =
        "0f67a713-44ab-44bc-8ffc-46c6c5351e85";
    public static readonly string AccountSubHeadTypeId_Cost_of_goods_sold =
        "47dd523d-8475-4fdd-b144-075a9bac6f31";
    public static readonly string AccountSubHeadTypeId_Operating_Cost_Expenses =
        "e8313ac9-5f15-412c-8117-64f14cdd7bf1";
    public static readonly string AccountSubHeadTypeId_Cash_Bank_Balance =
        "de7a3281-7288-4100-aa64-3f1caa03e9d4";

    public static readonly string TransactionHeadId_OfficeEquipment =
        "555cf380-0b29-465e-b005-4b07a9c3f93a";
    public static readonly string TransactionHeadId_Laboratory_Library =
        "0840e4a9-32fc-4bcd-ba4d-7a84817f9734";
    public static readonly string TransactionHeadId_Cash = "e935ec45-3028-4885-8f29-2f004c59b14a";
    public static readonly string TransactionHeadId_Bank = "56f22682-94e7-4fc3-992c-5bdad9d4711f";
    public static readonly string TransactionHeadId_CustomerFundDeposit =
        "a779e725-9d27-4f61-a3c7-06ce02a88e83";
    public static readonly string TransactionHeadId_CustomerLateFee =
        "fdf4e135-35ce-4c1d-aba1-2841c32efc86";

    public static readonly string FinancialYearId_2024_2025 =
        "4aaf9c77-a9fd-497f-b10f-4550c46399b7";

    public static readonly string Company = "e4cf48ff-b5a5-4f82-8d66-9f956cbe02f3";
    public static readonly string Branch = "496f908b-8ca6-4fea-b1d3-e031bc04d4e4";
    public static readonly string Warehouse = "66620949-5066-474f-876f-9e79062e17e7";
    public static readonly string UnitOfMeasurement = "d1c8a9e5-3b2c-4f0a-9c7e-8f5a6b7c8d9e";
    public static readonly string ProductCategory = "a1b2c3d4-e5f6-7890-1234-56789abcdef0";
    public static readonly string ProductBrand = "0f1e2d3c-4b5a-6978-90ab-cdef12345678";

    public static readonly string Department = "e4cf45ff-b5a5-4f82-8d66-7f958cbe02f3";
    public static readonly string Designation = "296f909b-8ca6-4fea-b1d3-e031bc03d4e4";
    public static readonly string Employee = "66520949-5067-474f-876f-9e79062e17e7";
    public static readonly string Employee_Two = "86520949-5067-474f-876f-9e79062e17e1";

    public static readonly string CustomerCategory = "e4cf45ff-b5a5-4f82-4d66-6f958cbe02f3";
    public static readonly string Customer = "46520949-9067-274r-876f-9f79062e17e7";
    public static readonly string Customer_Two = "84520949-5067-474f-876f-9h79062e17e1";
}
