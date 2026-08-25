export enum ModuleTypeEnum {
    Menu_Group = 0,
    Dashboard = 1,
    UserManagement_User = 2,
    Registration_Member = 3,
    Registration_Account = 4,
    Accounts_FinancialYear = 5,
    Accounts_AccountHead = 6,
    Accounts_AccountSubHead = 7,
    Accounts_FeeParticular = 8,
    Accounts_FeesBook = 9,
    Accounts_Voucher = 10,
    Accounts_TransactionHead = 11,
    Transaction_PaymentSchedule = 12,
    Transaction_Deposit = 13,
    Transaction_Adjustment = 14,
}
export enum EntityType {
    Organization = 1,
    Role = 2,
    User = 3,
    Member = 4,
    Account = 5,
    Deposit = 6,
    Adjustment = 7
}
export enum ButtonPermissionType {
    Add = 'Add',
    Edit = 'Edit',
    Delete = 'Delete',
}
export enum UserTypeEnum {
    User = 0,
    Admin = 1,
    SuperAdmin = 2,
}

// export enum UserType {
//     SuperAdmin = 'Super Admin',
//     Admin = 'Admin',
//     Teacher = 'Teacher',
//     Student = 'Student',
// }

export enum ActiveStatus {
    Inactive = 'Inactive',
    Active = 'Active'
}