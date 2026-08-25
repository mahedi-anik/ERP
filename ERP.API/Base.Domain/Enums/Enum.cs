using System.Text.Json.Serialization;

namespace Base.Domain.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ActiveStatus
{
    Inactive = 0,
    Active = 1,
}

public enum UserTypeEnum
{
    User = 0,
    Admin = 1,
    SuperAdmin = 2,
}

public enum ScheduleGenerationMode
{
    None = 0,
    Auto = 1,
    Manual = 2,
}

public enum ScheduleTypeEnum
{
    None = 0,
    Monthly = 1,
    HalfYearly = 2,
    Yearly = 3,
}

public enum PenaltyRecurrence
{
    OneTime,
    Monthly,
}

public enum SortOrder
{
    Ascending,
    Descending,
}

public enum TransactionType
{
    Payment = 1,
    CreditVoucher = 2,
    DebitVoucher = 3,
    JournalVoucher = 4,
    ContraVoucher = 5,
}

public enum TranSide
{
    Debit = 1,
    Credit = 2,
}

public enum TransactionEffect : short
{
    Decrease = -1,
    None = 0,
    Increase = 1,
}

public enum ModuleTypeEnum
{
    Menu_Group = 0,
    Dashboard = 1,
    UserManagement_User = 2,
    Registration_Member = 3,
    Registration_Account = 4,
    Accounts_FinancialYear = 5,
    Accounts_AccountHead = 6,
    Accounts_AccountSubHead = 7,
    Accounts_Voucher = 8,
    Accounts_Voucher_CR = 9,
    Accounts_Voucher_DR = 10,
    Accounts_TransactionHead = 11,
    Transaction_PaymentTransaction = 12,
    Transaction_Deposit = 13,
    Transaction_Adjustment = 14,
    Company = 15,
    Inventory_Product_Setup = 16,
    Inventory_Purchase = 17,
    PurchaseOrder = 18,
    SalesOrder = 19,
    ReturnOrder = 20,
    HRM = 21,
    CRM = 22,

}

public enum ModuleActionEnum
{
    View = 0,
    Add = 1,
    Edit = 2,
    Delete = 3,
}

public enum StudentStatusEnum
{
    Active = 0,
    Inactive = 1,
}

public enum EmployeeStatusEnum
{
    Active = 0,
    Inactive = 1,
}

public enum IDInitializePeriodEnum : short
{
    Never = 1,
    Yearly = 2,
    Monthly = 3,
    Daily = 4,
}

public enum StatusEnum : short
{
    Active = 1,
    Discontinued = 2,
}

public enum EntityTypeEnum
{
    Organization = 1,
    Role = 2,
    User = 3,
}

public enum StorageTypeEnum
{
    FileStorage = 1,
    Database = 2,
}

public enum FileSubDirectoryTypeEnum
{
    Member = 1,
    Product = 2,
    Company = 3,
    Employee = 4,
}

public enum presentAddressLocationTypeEnum
{
    InsideBangladesh = 1,
    OutsideBangladesh = 2,
}

public enum permanentAddressLocationTypeEnum
{
    InsideBangladesh = 1,
    OutsideBangladesh = 2,
}

public enum attendanceStatus
{
    Present = 1,
    Absent = 2,
    Leave = 3,
}

public enum leaveStatus
{
    Pending = 1,
    Approved = 2,
    Rejected = 3,
}

public enum leavePayStatus
{
    Payble = 1,
    NotPayble = 2,
}

public enum PaymentScheduleStatus
{
    Unpaid = 0,
    PartiallyPaid = 1,
    Paid = 2,
}

public enum PaymentFilterStatus
{
    All = 0,
    DueOnly = 1,
    Paid = 2,
    DueIncludingCurrentMonth = 3,
}

public enum PaymentModeEnum
{
    Cash = 0,
    Bank = 1,
    bKash = 2,
    Nagad = 3,
    Rocket = 4,
    OtherMB = 5,
    AccountFMA = 6,
    OAtoMA = 7,
    MAtoOA = 8,
}

public enum DepositType
{
    Installment = 0,
    Adjustment = 1,
    ExtraDeposit = 2,
    AuditDeposit = 3,
    LoanPayment = 4,
    Penalty = 5,
    Other = 6,
    AdmissionFee = 7,
}

public enum AdjustmentType
{
    Installment = 0,
    Adjustment = 1,
    ExtraDeposit = 2,
    AuditDeposit = 3,
    LoanPayment = 4,
    Penalty = 5,
    ProfitShare = 6,
    Other = 7,
    AdmissionFee = 8,
}

public enum SubscriberType
{
    ORGANIZATION = 1,
    ROLE = 2,
    USER = 3,
}

public enum ComparisonTypeEnum : short
{
    EqualTo = 1,
    GreaterThan = 2,
    LessThan = 3,
    GreaterOrEqualTo = 4,
    LessOrEqualTo = 5,
    Between = 6,
    NotEqualTo = 7,
    Contains = 8,
    DoesNotContain = 9,
    IsNull = 10,
    IsNotNull = 11,
    ContainsInList = 12,
}

public enum FilterConditionType : short
{
    And = 0,
    Or = 1,
}

//public enum ApprovalModuleEnum : short
//{
//    None = 0,
//    FinancialRequisition = 1,
//    Cost = 2,
//    Deposit = 3,
//    Airticket = 4,
//}

//public enum ApprovalActionEnum : short
//{
//    None = 0,
//    Pending = 1,
//    Submit = 2,
//    Approved = 3,
//    Reject = 4,
//    Return = 5,
//    Accept = 6,
//    Amend = 7,
//}

//public enum TranApprovalActorTypeEnum : short
//{
//    AnyBody = 0,
//    User = 1,
//    ActionGroup = 2,
//    FixedAHNode = 3,
//    RelativeAHNode = 4,
//    FixedDepartment = 5,
//}

//public enum TranApprovalActionStatusEnum : short
//{
//    WaitingForAction = 0,
//    ActedByOwn = 1,
//    ActedByOther = 2,
//}

public enum TransactionStatus : short
{
    None = 0,
    Draft = 1,
    Submitted = 2,
    Approved = 3,
    Return = 4,
    Reject = 5,
    Cancel = 6,
}

public enum ActorTypeEnum : short
{
    Anybody = 0,
    User = 1,
    Role = 2,
    ActionGroup = 3,
    ApprovalHierarchy = 4,
    RelativeApprovalHierarchy = 5,
}

public enum ActionPendingToTypeEnum : short
{
    User = 1,
    WFStep = 2,
}

public enum WorkFlowTranStatus : short
{
    Pending = 0,
    Performed = 1,
    OverRided = 2,
}

public enum TransactionDirectionEnum : short
{
    Forward = 1,
    Reverse = 2,
}

public enum WFReturnToTypeEnum : short
{
    ReturnToSelected = 1,
    RetunToImmediate = 2,
    ReturnToInitiator = 3,
}

public enum NotificationSetupType : short
{
    General = 1,
    Reminder = 2,
}

public enum NotificationRecipientType : short
{
    User = 1,
    Object = 2,
    Role = 3,
    ActionGroup = 4,
}

public enum NotificationType : short
{
    SMS = 1,
    Email = 2,
    Push = 3,
}

public enum TimeIntervalType : short
{
    All = 0,
    Second = 1,
    Minute = 2,
    Hour = 3,
    Day = 4,
    Week = 5,
    Month = 6,
    Year = 7,
}

public enum ApprovalEntityType : short
{
    Anybody = 0,
    User = 1,
    Role = 2,
    ActionGroup = 3,
}

public enum HierarchyGroupEnum : short
{
    DEPOSIT_APPROVAL = 1,
    ADJUSTMENT_APPROVAL = 1,
}

public enum ReturnOrderStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2,
    Completed = 3,
    Cancelled = 4
}

public enum ProductCondition
{
    Good = 1,
    Damaged = 2,
    Defective = 3
}

