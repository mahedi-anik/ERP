using Base.Domain.Entities.CRM;
using Base.Domain.Entities.HRM;

namespace Application.DataModel.SeeDatas;

public static class SeedDataCRM
{
    public static List<CustomerCategory> CustomerCategories
    {
        get
        {
            List<CustomerCategory> CustomerCategories =
            [
                new CustomerCategory()
                {
                    Id = Base.Shared.Constants.SeedDataConstants.CustomerCategory,
                    CategoryName = "Platinum",
                    CreatedBy = Base.Shared.Constants.SeedDataConstants.UserId_SuperAdmin,
                }
               ];
            return CustomerCategories;
        }
    }

    public static List<Customer> Customers
    {
        get
        {
            List<Customer> Customers =
            [
                new Customer()
                {
                    Id = Base.Shared.Constants.SeedDataConstants.Customer,
                    BranchId = Base.Shared.Constants.SeedDataConstants.Branch,
                    CustomerCategoryId = Base.Shared.Constants.SeedDataConstants.CustomerCategory,
                    CustomerName = "Walk-In-Customer",
                    IsActive = true,
                    CreatedBy = Base.Shared.Constants.SeedDataConstants.UserId_SuperAdmin,
                },
                new Customer()
                {
                    Id = Base.Shared.Constants.SeedDataConstants.Customer_Two,
                    BranchId = Base.Shared.Constants.SeedDataConstants.Branch,
                    CustomerCategoryId = Base.Shared.Constants.SeedDataConstants.CustomerCategory,
                    CustomerName = "Customer",
                    IsActive = true,
                    CreatedBy = Base.Shared.Constants.SeedDataConstants.UserId_SuperAdmin,
                }
                ];
            return Customers;
        }
    }

}
