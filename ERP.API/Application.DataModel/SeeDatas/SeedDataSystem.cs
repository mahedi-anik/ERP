using Base.Domain.Entities.System;
using Base.Domain.Enums;
using Base.Shared.Constants;

namespace Application.DataModel.SeeDatas;

public static class SeedDataSystem
{
    public static List<IDGenScheme> IdGenSchemes
    {
        get
        {
            List<IDGenScheme> IdGenSchemes =
            [
                new IDGenScheme()
                {
                    Id = SeedDataConstants.IdGenschemeId_MemberCode,
                    ModuleID = ModuleTypeEnum.Registration_Member,
                    ObjectID = ModuleTypeEnum.Registration_Member.ToString(),
                    ItemID = "MemberCode",
                    Prefix = "EMP",
                    Separator = "-",
                    InheritedObject = null,
                    InheritedProperty = null,
                    InitializePeriod = IDInitializePeriodEnum.Never,
                    Postfix = null,
                    SerialFormat = "000",
                    NotGenSerialNo = false,
                    DateFormat = null,
                    IsActive = true,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    CreatedDate = DateTime.Now,
                },
                new IDGenScheme()
                {
                    Id = SeedDataConstants.IdGenschemeId_AccountNumber,
                    ModuleID = ModuleTypeEnum.Registration_Account,
                    ObjectID = ModuleTypeEnum.Registration_Account.ToString(),
                    ItemID = "AccountNo",
                    Prefix = "ACC",
                    Separator = "-",
                    InheritedObject = null,
                    InheritedProperty = null,
                    InitializePeriod = IDInitializePeriodEnum.Never,
                    Postfix = null,
                    SerialFormat = "000",
                    NotGenSerialNo = false,
                    DateFormat = null,
                    IsActive = true,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    CreatedDate = DateTime.Now,
                },
                new IDGenScheme()
                {
                    Id = SeedDataConstants.IdGenschemeId_Purchase,
                    ModuleID = ModuleTypeEnum.PurchaseOrder,
                    ObjectID = ModuleTypeEnum.PurchaseOrder.ToString(),
                    ItemID = "ChallanNo",
                    Prefix = "PO",
                    Separator = "-",
                    InheritedObject = null,
                    InheritedProperty = null,
                    InitializePeriod = IDInitializePeriodEnum.Never,
                    Postfix = null,
                    SerialFormat = "000",
                    NotGenSerialNo = false,
                    DateFormat = null,
                    IsActive = true,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    CreatedDate = DateTime.Now,
                },
                new IDGenScheme()
                {
                    Id = SeedDataConstants.IdGenschemeId_Sales,
                    ModuleID = ModuleTypeEnum.SalesOrder,
                    ObjectID = ModuleTypeEnum.SalesOrder.ToString(),
                    ItemID = "InvoiceNo",
                    Prefix = "SO",
                    Separator = "-",
                    InheritedObject = null,
                    InheritedProperty = null,
                    InitializePeriod = IDInitializePeriodEnum.Never,
                    Postfix = null,
                    SerialFormat = "000",
                    NotGenSerialNo = false,
                    DateFormat = null,
                    IsActive = true,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    CreatedDate = DateTime.Now,
                },
                new IDGenScheme()
                {
                    Id = SeedDataConstants.IdGenschemeId_Return,
                    ModuleID = ModuleTypeEnum.ReturnOrder,
                    ObjectID = ModuleTypeEnum.ReturnOrder.ToString(),
                    ItemID = "ReturnNo",
                    Prefix = "RO",
                    Separator = "-",
                    InheritedObject = null,
                    InheritedProperty = null,
                    InitializePeriod = IDInitializePeriodEnum.Never,
                    Postfix = null,
                    SerialFormat = "000",
                    NotGenSerialNo = false,
                    DateFormat = null,
                    IsActive = true,
                    CreatedBy = SeedDataConstants.UserId_SuperAdmin,
                    CreatedDate = DateTime.Now,
                },
            ];

            return IdGenSchemes;
        }
    }
}
