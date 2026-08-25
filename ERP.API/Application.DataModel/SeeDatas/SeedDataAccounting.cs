using Base.Domain.Entities.Accounting;
using Base.Shared.Constants;

namespace Application.DataModel.SeeDatas;

public class SeedDataAccounting
{
    #region Accounting

    public static List<AccountHeadTypes> AccountHeadTypes
    {
        get
        {
            List<AccountHeadTypes> accountHeadTypes =
            [
                new AccountHeadTypes()
                {
                    Id = SeedDataConstants.AccountHead_Asset,
                    SequenceId = 1,
                    AccountHeadTypeName = "Asset",
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    IsActive = true,
                },
                new AccountHeadTypes()
                {
                    Id = SeedDataConstants.AccountHead_Income,
                    SequenceId = 2,
                    AccountHeadTypeName = "Income",
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    IsActive = true,
                },
                new AccountHeadTypes()
                {
                    Id = SeedDataConstants.AccountHead_Liability,
                    SequenceId = 3,
                    AccountHeadTypeName = "Liability",
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    IsActive = true,
                },
                new AccountHeadTypes()
                {
                    Id = SeedDataConstants.AccountHead_Expenditure,
                    SequenceId = 4,
                    AccountHeadTypeName = "Expenditure",
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    IsActive = true,
                },
            ];

            return accountHeadTypes;
        }
    }

    public static List<AccountSubHeadTypes> AccountSubHeadTypes
    {
        get
        {
            List<AccountSubHeadTypes> accountSubHeadTypes =
            [
                new AccountSubHeadTypes()
                {
                    Id = SeedDataConstants.AccountSubHead_FixedAsset,
                    AccountHeadTypeId = SeedDataConstants.AccountHead_Asset,
                    AccountSubHeadTypeName = "Fixed Asset",
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    IsActive = true,
                },
                new AccountSubHeadTypes()
                {
                    Id = SeedDataConstants.AccountSubHeadTypeId_CurrentAsset,
                    AccountHeadTypeId = SeedDataConstants.AccountHead_Asset,
                    AccountSubHeadTypeName = "Current Asset",
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    IsActive = true,
                },
                new AccountSubHeadTypes()
                {
                    Id = SeedDataConstants.AccountSubHeadTypeId_Revenue,
                    AccountHeadTypeId = SeedDataConstants.AccountHead_Income,
                    AccountSubHeadTypeName = "Revenue",
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    IsActive = true,
                },
                new AccountSubHeadTypes()
                {
                    Id = SeedDataConstants.AccountSubHeadTypeId_Non_Operating_Income,
                    AccountHeadTypeId = SeedDataConstants.AccountHead_Income,
                    AccountSubHeadTypeName = "Non Operating Income",
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    IsActive = true,
                },
                new AccountSubHeadTypes()
                {
                    Id = SeedDataConstants.AccountSubHeadTypeId_Penalty_Income,
                    AccountHeadTypeId = SeedDataConstants.AccountHead_Income,
                    AccountSubHeadTypeName = "Penalty Income",
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    IsActive = true,
                },
                new AccountSubHeadTypes()
                {
                    Id = SeedDataConstants.AccountSubHeadTypeId_Current_Liabilities,
                    AccountHeadTypeId = SeedDataConstants.AccountHead_Liability,
                    AccountSubHeadTypeName = "Current Liabilities",
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    IsActive = true,
                },
                new AccountSubHeadTypes()
                {
                    Id = SeedDataConstants.AccountSubHeadTypeId_Non_current_liabilities,
                    AccountHeadTypeId = SeedDataConstants.AccountHead_Liability,
                    AccountSubHeadTypeName = "Non-current liabilities",
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    IsActive = true,
                },
                new AccountSubHeadTypes()
                {
                    Id = SeedDataConstants.AccountSubHeadTypeId_Customer_Deposit_Liabilities,
                    AccountHeadTypeId = SeedDataConstants.AccountHead_Liability,
                    AccountSubHeadTypeName = "Customer Deposit",
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    IsActive = true,
                },
                new AccountSubHeadTypes()
                {
                    Id = SeedDataConstants.AccountSubHeadTypeId_Cost_of_goods_sold,
                    AccountHeadTypeId = SeedDataConstants.AccountHead_Expenditure,
                    AccountSubHeadTypeName = "Cost of goods sold",
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    IsActive = true,
                },
                new AccountSubHeadTypes()
                {
                    Id = SeedDataConstants.AccountSubHeadTypeId_Operating_Cost_Expenses,
                    AccountHeadTypeId = SeedDataConstants.AccountHead_Expenditure,
                    AccountSubHeadTypeName = "Operating Cost/Expenses",
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    IsActive = true,
                },
                new AccountSubHeadTypes()
                {
                    Id = SeedDataConstants.AccountSubHeadTypeId_Cash_Bank_Balance,
                    AccountHeadTypeId = SeedDataConstants.AccountHead_Asset,
                    AccountSubHeadTypeName = "Cash & Bank Balance",
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    IsActive = true,
                },
            ];

            return accountSubHeadTypes;
        }
    }

    public static List<TransactionHead> TransactionHeads
    {
        get
        {
            List<TransactionHead> transactionHeads =
            [
                new TransactionHead()
                {
                    Id = SeedDataConstants.TransactionHeadId_OfficeEquipment,
                    SequenceId = 1,
                    AccountHeadTypeId = SeedDataConstants.AccountHead_Asset,
                    AccountSubHeadTypeId = SeedDataConstants.AccountSubHead_FixedAsset,
                    TransactionHeadName = "Office Equipment",
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    IsActive = true,
                },
                new TransactionHead()
                {
                    Id = SeedDataConstants.TransactionHeadId_Laboratory_Library,
                    SequenceId = 2,
                    AccountHeadTypeId = SeedDataConstants.AccountHead_Asset,
                    AccountSubHeadTypeId = SeedDataConstants.AccountSubHead_FixedAsset,
                    TransactionHeadName = "Laboratory & Library",
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    IsActive = true,
                },
                new TransactionHead()
                {
                    Id = SeedDataConstants.TransactionHeadId_Cash,
                    SequenceId = 3,
                    AccountHeadTypeId = SeedDataConstants.AccountHead_Asset,
                    AccountSubHeadTypeId = SeedDataConstants.AccountSubHeadTypeId_Cash_Bank_Balance,
                    TransactionHeadName = "Cash In Hand",
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    IsActive = true,
                },
                new TransactionHead()
                {
                    Id = SeedDataConstants.TransactionHeadId_Bank,
                    SequenceId = 4,
                    AccountHeadTypeId = SeedDataConstants.AccountHead_Asset,
                    AccountSubHeadTypeId = SeedDataConstants.AccountSubHeadTypeId_Cash_Bank_Balance,
                    TransactionHeadName = "Bank",
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    IsActive = true,
                },
                new TransactionHead()
                {
                    Id = SeedDataConstants.TransactionHeadId_CustomerFundDeposit,
                    SequenceId = 5,
                    AccountHeadTypeId = SeedDataConstants.AccountHead_Liability,
                    AccountSubHeadTypeId =
                        SeedDataConstants.AccountSubHeadTypeId_Customer_Deposit_Liabilities,
                    TransactionHeadName = "Customer Fund Deposit",
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    IsActive = true,
                },
                new TransactionHead()
                {
                    Id = SeedDataConstants.TransactionHeadId_CustomerLateFee,
                    SequenceId = 6,
                    AccountHeadTypeId = SeedDataConstants.AccountHead_Income,
                    AccountSubHeadTypeId = SeedDataConstants.AccountSubHeadTypeId_Penalty_Income,
                    TransactionHeadName = "Customer Late Fee",
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    IsActive = true,
                },
            ];

            return transactionHeads;
        }
    }

    public static List<FinancialYear> FinancialYears
    {
        get
        {
            List<FinancialYear> financialYears =
            [
                new FinancialYear()
                {
                    Id = SeedDataConstants.FinancialYearId_2024_2025,
                    SequenceId = 1,
                    FinancialYearName = "2024-2025",
                    StartDate = DateTime.Parse("2024-01-01"),
                    EndDate = DateTime.Parse("2024-12-31"),
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    IsActive = true,
                },
            ];

            return financialYears;
        }
    }

    #endregion
}
