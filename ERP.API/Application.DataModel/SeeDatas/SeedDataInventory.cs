using Base.Domain.Entities.Company;
using Base.Domain.Entities.InventoryManagement;

namespace Application.DataModel.SeeDatas;

public static class SeedDataInventory
{
    public static List<Company> Companies
    {
        get
        {
            List<Company> Companies =
            [
                new Company()
                {
                    Id = Base.Shared.Constants.SeedDataConstants.Company,
                    CompanyName = "Main Warehouse",
                    Address = "Dhaka",
                    PhoneNumber = "01723894483",
                    Email = "company@gmail.com",
                    Website = "www.company.com",
                    TaxId = "123456789",
                    CreatedBy = Base.Shared.Constants.SeedDataConstants.UserId_SuperAdmin,
                }
               ];
            return Companies;
        }
    }
    public static List<Branch> Branches
    {
        get
        {
            List<Branch> Branches =
            [
                new Branch()
                {
                    Id = Base.Shared.Constants.SeedDataConstants.Branch,
                    CompanyId = Base.Shared.Constants.SeedDataConstants.Company,
                    SequenceId = 1,
                    Address = "Dhaka",
                    PhoneNumber = "01723894483",
                    Email = "company@gmail.com",
                    CreatedBy = Base.Shared.Constants.SeedDataConstants.UserId_SuperAdmin,
                }
               ];
            return Branches;
        }
    }

    public static List<Warehouse> Warehouses
    {
        get
        {
            List<Warehouse> Warehouses =
            [
                new Warehouse()
                {
                    Id = Base.Shared.Constants.SeedDataConstants.Warehouse,
                    BranchId = Base.Shared.Constants.SeedDataConstants.Branch,
                    WarehouseName = "Main Warehouse",
                    Location = "Dhaka",
                    ManagerName = "John Doe",
                    ContactNumber = "01723894483",
                    CreatedBy = Base.Shared.Constants.SeedDataConstants.UserId_SuperAdmin,
                }
                ];
            return Warehouses;
        }
    }

    public static List<UnitOfMeasurement> UnitOfMeasurements
    {
        get
        {
            List<UnitOfMeasurement> UnitOfMeasurements =
            [
                new UnitOfMeasurement()
                {
                    Id = Base.Shared.Constants.SeedDataConstants.UnitOfMeasurement,
                    MeasurementName = "Piece",
                    Description = "Unit for counting individual items",
                    CreatedBy = Base.Shared.Constants.SeedDataConstants.UserId_SuperAdmin,
                }
                ];
            return UnitOfMeasurements;
        }
    }
    public static List<ProductCategory> ProductCategories
    {
        get
        {
            List<ProductCategory> ProductCategories =
            [
                new ProductCategory()
                {
                    Id = Base.Shared.Constants.SeedDataConstants.ProductCategory,
                    CategoryName = "Electronics",
                    Description = "Electronic items and gadgets",
                    CreatedBy = Base.Shared.Constants.SeedDataConstants.UserId_SuperAdmin,
                }
                ];
            return ProductCategories;
        }
    }
    public static List<ProductBrand> ProductBrands
    {
        get
        {
            List<ProductBrand> ProductBrands =
            [
                new ProductBrand()
                {
                    Id = Base.Shared.Constants.SeedDataConstants.ProductBrand,
                    BrandName = "ABC",
                    Description = "ABC products",
                    CreatedBy = Base.Shared.Constants.SeedDataConstants.UserId_SuperAdmin,
                }
                ];
            return ProductBrands;
        }
    }
}
