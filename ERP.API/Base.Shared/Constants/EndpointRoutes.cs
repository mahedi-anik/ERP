namespace Base.Shared.Constants;

public static class EndpointRoutes
{
    public const string Action_Ping = "Ping";

    public const string Action_AuthenticateToken = "AuthenticateToken";
    public const string Action_ValidateToken = "ValidateToken";

    public const string Action_GetFile = "GetFile";
    public const string Action_UploadFile = "UploadFile";
    public const string Action_DownloadFile = "DownloadFile";

    public const string Action_GetUser = "GetUser";
    public const string Action_GetUsers = "GetUsers";
    public const string Action_GetLoggedInUser = "GetLoggedInUser";
    public const string Action_AddUser = "AddUser";
    public const string Action_UpdateUser = "UpdateUser";
    public const string Action_UpdateLoggedInUser = "UpdateLoggedInUser";
    public const string Action_DeleteUser = "DeleteUser";
    public const string Action_UpdateLoggInUserPassword = "UpdateLoggedInUserPassword";
    public const string Action_UpdateUserPassword = "UpdateUserPassword";
    public const string Action_ResetUserPassword = "ResetUserPassword";
    public const string Action_UpdateUserStatus = "UpdateUserStatus";
    public const string Action_UpdateUserRoles = "UpdateUserRoles";
    public const string Action_SendUserAccountActivationRequest =
        "SendUserAccountActivationRequest";
    public const string Action_VerifyUserAccountActivationRequest =
        "VerifyUserAccountActivationRequest";

    public const string Action_GetRole = "GetRole";
    public const string Action_GetRoles = "GetRoles";
    public const string Action_GetUserRoles = "GetUserRoles";
    public const string Action_AddRole = "AddRole";
    public const string Action_UpdateRole = "UpdateRole";
    public const string Action_DeleteRole = "DeleteRole";

    public const string Action_GetAvailableModules = "GetAvailableModules";
    public const string Action_AddFeatureRoleMaps = "AddFeatureRoleMaps";

    public const string Action_GetEndPoints = "GetEndpoints";
    public const string Action_GetClaims = "GetClaims";
    public const string Action_AddClaimPermission = "AddClaimPermission";

    public const string Action_CreateEmailTemplate = "CreateEmailTemplate";
    public const string Action_GetEmailTemplate = "GetEmailTemplate";
    public const string Action_GetEmailTemplateByPurpose = "GetEmailTemplateByPurpose";
    public const string Action_UpdateEmailTemplate = "UpdateEmailTemplate";

    public const string Action_EnqueueEmailMessage = "EnqueueEmailMessage";

    public const string Action_AddLanguageApp = "AddLanguageApp";
    public const string Action_AddLanguageResources = "AddLanguageResources";
    public const string Action_GetLanguageApp = "GetLanguageApp";
    public const string Action_GetLanguageResourcesInFormat = "GetLanguageResourcesInFormat";

    #region Organization

    public const string Action_GetOrganization = "GetOrganization";
    public const string Action_GetLoggedInUserOrganization = "GetLoggedInUserOrganization";
    public const string Action_GetOrganizations = "GetOrganizations";
    public const string Action_GetOrganizationsUsageStatistics = "GetOrganizationsUsageStatistics";
    public const string Action_GetOrganizationStatusCounts = "GetOrganizationStatusCounts";
    public const string Action_AddOrganization = "AddOrganization";
    public const string Action_UpdateOrganization = "UpdateOrganization";
    public const string Action_DeleteOrganization = "DeleteOrganization";
    public const string Action_DeactivateOrganization = "DeactivateOrganization";
    public const string Action_ReactivateOrganization = "ReactivateOrganization";

    #endregion

    #region Organization Settings

    public const string Action_GetOrganizationSetting = "GetOrganizationSetting";
    public const string Action_GetOrganizationSettingByOrganizationId =
        "GetOrganizationSettingByOrganizationId";
    public const string Action_GetOrganizationSettings = "GetOrganizationSettings";
    public const string Action_SetOrganizationSetting = "SetOrganizationSetting";

    #endregion

    #region Organization ScheduleGeneration Rule

    public const string Action_GetOrganizationScheduleGenerationRule =
        "GetOrganizationScheduleGenerationRule";
    public const string Action_GetOrganizationScheduleGenerationRules =
        "GetOrganizationScheduleGenerationRules";
    public const string Action_AddOrganizationScheduleGenerationRule =
        "AddOrganizationScheduleGenerationRule";
    public const string Action_UpdateOrganizationScheduleGenerationRule =
        "UpdateOrganizationScheduleGenerationRule";
    public const string Action_DeleteOrganizationScheduleGenerationRule =
        "DeleteOrganizationScheduleGenerationRule";

    #endregion

    public const string Action_GetDashboard = "GetDashboard";

    public const string Action_GetMember = "GetMember";
    public const string Action_GetMembers = "GetMembers";
    public const string Action_AddMember = "AddMember";
    public const string Action_UpdateMember = "UpdateMember";
    public const string Action_DeleteMember = "DeleteMember";
    public const string Action_UpdateMemberStatus = "UpdateMemberStatus";

    public const string Action_GetAccount = "GetAccount";
    public const string Action_GetAccounts = "GetAccounts";
    public const string Action_GetAccountsWithDue = "GetAccountsWithDue";
    public const string Action_GetAccountsByMember = "GetAccountsByMember";
    public const string Action_AddAccount = "AddAccount";
    public const string Action_UpdateAccount = "UpdateAccount";
    public const string Action_DeleteAccount = "DeleteAccount";

    public const string Action_GetAccountsHeadType = "GetAccountsHeadType";
    public const string Action_GetAccountsHeadTypes = "GetAccountsHeadTypes";
    public const string Action_CreateAccountsHeadType = "CreateAccountsHeadType";
    public const string Action_UpdateAccountsHeadType = "UpdateAccountsHeadType";
    public const string Action_DeleteAccountsHeadType = "DeleteAccountsHeadType";

    public const string Action_GetAccountsSubHeadType = "GetAccountsSubHeadType";
    public const string Action_GetAccountsSubHeadTypes = "GetAccountsSubHeadTypes";
    public const string Action_GetAccountSubHeadTypesByAccountsHead =
        "GetAccountSubHeadTypesByAccountsHead";
    public const string Action_CreateAccountsSubHeadType = "CreateAccountsSubHeadType";
    public const string Action_UpdateAccountsSubHeadType = "UpdateAccountsSubHeadType";
    public const string Action_DeleteAccountsSubHeadType = "DeleteAccountsSubHeadType";

    public const string Action_GetFinancialYear = "GetFinancialYear";
    public const string Action_GetFinancialYears = "GetFinancialYears";
    public const string Action_CreateFinancialYear = "CreateFinancialYear";
    public const string Action_UpdateFinancialYear = "UpdateFinancialYear";
    public const string Action_DeleteFinancialYear = "DeleteFinancialYear";

    public const string Action_GetTransactionHead = "GetTransactionHead";
    public const string Action_GetTransactionHeads = "GetTransactionHeads";
    public const string Action_CreateTransactionHead = "CreateTransactionHead";
    public const string Action_UpdateTransactionHead = "UpdateTransactionHead";
    public const string Action_DeleteTransactionHead = "DeleteTransactionHead";
    public const string Action_GetTransactionHeadsByAccountsHeadSubHead =
        "GetTransactionHeadsByAccountsHeadSubHead";

    public const string Action_GetCRVouchersByVoucerNo = "GetCRVouchersByVoucerNo";
    public const string Action_GetCRVoucherById = "GetCRVoucherById";
    public const string Action_GetCRVouchers = "GetCRVouchers";
    public const string Action_AddCRVouchers = "AddCRVouchers";
    public const string Action_UpdateCRVouchers = "UpdateCRVouchers";
    public const string Action_DeleteCRVouchers = "DeleteCRVouchers";

    public const string Action_GetDRVouchers = "GetDRVouchers";
    public const string Action_GetDRVouchersByVoucerNo = "GetDRVouchersByVoucerNo";
    public const string Action_CreateDRVouchers = "CreateDRVouchers";
    public const string Action_UpdateDRVouchers = "UpdateDRVouchers";
    public const string Action_DeleteDRVouchers = "DeleteDRVouchers";

    public const string Action_GetJVVouchers = "GetJVVouchers";
    public const string Action_GetJVVouchersByVoucerNo = "GetJVVouchersByVoucerNo";
    public const string Action_CreateJVVouchers = "CreateJVVouchers";
    public const string Action_UpdateJVVouchers = "UpdateJVVouchers";
    public const string Action_DeleteJVVouchers = "DeleteJVVouchers";

    public const string Action_GetStudentTransactionsByStudentId =
        "GetStudentTransactionsByStudentId";
    public const string Action_GetDuePaymentByStudentId = "GetDuePaymentByStudentId";
    public const string Action_CreateStudentTransaction = "CreateStudentTransaction";

    public const string Action_GetPaymentSchedules = "GetPaymentSchedules";
    public const string Action_GetPaymentSchedulesTotalAmount = "GetPaymentSchedulesTotalAmount";

    #region Transactions

    #region Deposits

    public const string Action_GetDeposit = "GetDeposit";
    public const string Action_GetDeposits = "GetDeposits";
    public const string Action_GetDepositsByMember = "GetDepositsByMember";
    public const string Action_GetDepositsTotal = "GetDepositsTotal";
    public const string Action_AddDeposit = "AddDeposit";
    public const string Action_UpdateDeposit = "UpdateDeposit";
    public const string Action_DeleteDeposit = "DeleteDeposit";

    #endregion

    #region Adjustments

    public const string Action_GetAdjustment = "GetAdjustment";
    public const string Action_GetAdjustments = "GetAdjustments";
    public const string Action_GetAdjustmentsByMember = "GetAdjustmentsByMember";
    public const string Action_GetAdjustmentsTotal = "GetAdjustmentsTotal";
    public const string Action_AddAdjustment = "AddAdjustment";
    public const string Action_UpdateAdjustment = "UpdateAdjustment";
    public const string Action_DeleteAdjustment = "DeleteAdjustment";

    #endregion

    #endregion

    public const string Action_GetWorkFlow = "GetWorkFlow";
    public const string Action_GetWorkFlows = "GetWorkFlows";
    public const string Action_GetWorkFlowStatuses = "GetWorkFlowStatuses";
    public const string Action_AddWorkFlow = "AddWorkFlow";
    public const string Action_UpdateWorkFlow = "UpdateWorkFlow";
    public const string Action_DeleteWorkFlow = "DeleteWorkFlow";

    #region EntitySubscriptionSetting

    public const string Action_GetEntitySubscriptionSetting = "GetEntitySubscriptionSetting";
    public const string Action_GetEntitySubscriptionSettings = "GetEntitySubscriptionSettings";
    public const string Action_AddEntitySubscriptionSettings = "AddEntitySubscriptionSettings";
    public const string Action_RemoveEntitySubscriptionSettings =
        "RemoveEntitySubscriptionSettings";
    public const string Action_CheckActiveEntitySubscriptionSettings =
        "CheckActiveEntitySubscriptionSettings";

    #endregion

    #region Inventory Management
    public const string Action_GetCompany = "GetCompany";
    public const string Action_GetCompanies = "GetCompanies";
    public const string Action_UpdateCompany = "UpdateCompany";

    public const string Action_GetBranch = "GetBranch";
    public const string Action_GetBranches = "GetBranches";
    public const string Action_CreateBranch = "CreateBranch";
    public const string Action_UpdateBranch = "UpdateBranch";

    public const string Action_GetUOM = "GetUOM";
    public const string Action_GetUOMs = "GetUOMs";
    public const string Action_CreateUOM = "CreateUOM";
    public const string Action_UpdateUOM = "UpdateUOM";

    public const string Action_GetProductBrand = "GetProductBrand";
    public const string Action_GetProductBrands = "GetProductBrands";
    public const string Action_CreateProductBrand = "CreateProductBrand";
    public const string Action_UpdateProductBrand = "UpdateProductBrand";

    public const string Action_GetProductCategory = "GetProductCategory";
    public const string Action_GetProductCategories = "GetProductCategories";
    public const string Action_CreateProductCategory = "CreateProductCategory";
    public const string Action_UpdateProductCategory = "UpdateProductCategory";

    public const string Action_GetProduct = "GetProduct";
    public const string Action_GetProducts = "GetProducts";
    public const string Action_GetProductsByCategory = "GetProductsByCategory";
    public const string Action_CreateProduct = "CreateProduct";
    public const string Action_UpdateProduct = "UpdateProduct";

    public const string Action_GetSupplier = "GetSupplier";
    public const string Action_GetSuppliers = "GetSuppliers";
    public const string Action_CreateSupplier = "CreateSupplier";
    public const string Action_UpdateSupplier = "UpdateSupplier";

    public const string Action_GetWarehouse = "GetWarehouse";
    public const string Action_GetWarehouses = "GetWarehouses";
    public const string Action_CreateWarehouse = "CreateWarehouse";
    public const string Action_UpdateWarehouse = "UpdateWarehouse";

    public const string Action_GetPurchaseOrder = "GetPurchaseOrder";
    public const string Action_GetPurchaseOrders = "GetPurchaseOrders";
    public const string Action_GetPurchaseOrdersByBranch = "GetPurchaseOrdersByBranch";
    public const string Action_CreatePurchaseOrder = "CreatePurchaseOrder";
    public const string Action_UpdatePurchaseOrder = "UpdatePurchaseOrder";

    public const string Action_GetSalesOrder = "GetSalesOrder";
    public const string Action_GetSalesOrders = "GetSalesOrders";
    public const string Action_GetSalesOrdersByBranch = "GetSalesOrdersByBranch";
    public const string Action_CreateSalesOrder = "CreateSalesOrder";
    public const string Action_UpdateSalesOrder = "UpdateSalesOrder";

    public const string Action_GetStockAvailability = "GetStockAvailability";
    public const string Action_GetAllStocksByBranch = "GetAllStocksByBranch";
    public const string Action_GetLowStockProducts = "GetLowStockProducts";

    public const string Action_GetCustomerCategory = "GetCustomerCategory";
    public const string Action_GetCustomerCategories = "GetCustomerCategories";
    public const string Action_CreateCustomerCategory = "CreateCustomerCategory";
    public const string Action_UpdateCustomerCategory = "UpdateCustomerCategory";

    public const string Action_GetCustomer = "GetCustomer";
    public const string Action_GetCustomers = "GetCustomers";
    public const string Action_CreateCustomer = "CreateCustomer";
    public const string Action_UpdateCustomer = "UpdateCustomer";

    public const string Action_GetDepartment = "GetDepartment";
    public const string Action_GetDepartments = "GetDepartments";
    public const string Action_CreateDepartment = "CreateDepartment";
    public const string Action_UpdateDepartment = "UpdateDepartment";

    public const string Action_GetDesignation = "GetDesignation";
    public const string Action_GetDesignations = "GetDesignations";
    public const string Action_GetDesignationsByDepartment = "GetDesignationsByDepartment";
    public const string Action_CreateDesignation = "CreateDesignation";
    public const string Action_UpdateDesignation = "UpdateDesignation";

    public const string Action_GetEmployee = "GetEmployee";
    public const string Action_GetEmployees = "GetEmployees";
    public const string Action_CreateEmployee = "CreateEmployee";
    public const string Action_UpdateEmployee = "UpdateEmployee";

    #endregion

    #region Reports
    public const string Action_GetReport = "GetReport";
    public const string Action_GetPurchaseOrderReport = "GetPurchaseOrderReport";
    public const string Action_GetSalesOrderReport = "GetSalesOrderReport";
    public const string Action_GetDateWiseProductPurchaseReport = "GetDateWiseProductPurchaseReport";
    public const string Action_GetProductDateWisePurchaseReport = "GetProductDateWisePurchaseReport";
    public const string Action_GetSupplierDateWiseProductPurchaseReport = "GetSupplierDateWiseProductPurchaseReport";
    public const string Action_GetDateWiseProductSalesReport = "GetDateWiseProductSalesReport";
    public const string Action_GetProductDateWiseSalesReport = "GetProductDateWiseSalesReport";
    public const string Action_GetSupplierDateWiseProductSalesReport = "GetSupplierDateWiseProductSalesReport";
    public const string Action_GetSalesmanDateWiseProductSalesReport = "GetSalesmanDateWiseProductSalesReport";
    public const string Action_GetCustomerDateWiseProductSalesReport = "GetCustomerDateWiseProductSalesReport";
    public const string Action_GetAvailableStockReport = "GetAvailableStockReport";
    public const string Action_GetLowStockAlertReport = "GetLowStockAlertReport";
    public const string Action_GetProfitMarginReport = "GetProfitMarginReport";
    public const string Action_GetStockMovementReport = "GetStockMovementReport";
    public const string Action_GetSupplierWiseAvailableStockReport = "GetSupplierWiseAvailableStockReport";
    public const string Action_GetTopSellingProductsReport = "GetTopSellingProductsReport";
    public const string Action_GetWarehouseWiseAvailableStockReport = "GetWarehouseWiseAvailableStockReport";
    public const string Action_GetPurchaseSalesComparisonReport = "GetPurchaseSalesComparisonReport";

    #endregion
}
