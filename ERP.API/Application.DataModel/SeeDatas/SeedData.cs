using Base.Domain.Entities.Accounting;
using Base.Domain.Entities.Company;
using Base.Domain.Entities.CRM;
using Base.Domain.Entities.HRM;
using Base.Domain.Entities.Identity;
using Base.Domain.Entities.InventoryManagement;
using Base.Domain.Entities.System;
using Base.Domain.Entities.Workflows;
using Microsoft.EntityFrameworkCore;

namespace Application.DataModel.SeeDatas;

public static class SeedData
{
    public static void Seed(this ModelBuilder modelBuilder)
    {
        // System
        modelBuilder.Entity<IDGenScheme>().HasData(SeedDataSystem.IdGenSchemes);

        // Identity
        modelBuilder.Entity<AppModule>().HasData(SeedDataIdentity.AppModules);
        modelBuilder.Entity<AppFeature>().HasData(SeedDataIdentity.AppFeatures);
        modelBuilder.Entity<FeatureModuleMap>().HasData(SeedDataIdentity.FeatureModuleMaps);

        modelBuilder.Entity<Organization>().HasData(SeedDataIdentity.Organization);
        modelBuilder.Entity<OrganizationSetting>().HasData(SeedDataIdentity.OrganizationSettings);
        modelBuilder
            .Entity<OrganizationScheduleGenerationRule>()
            .HasData(SeedDataIdentity.OrganizationScheduleGenerationRules);
        modelBuilder
            .Entity<OrganizationFeatureMap>()
            .HasData(SeedDataIdentity.OrganizationFeatureMaps);

        modelBuilder.Entity<AppUser>().HasData(SeedDataIdentity.Users);
        modelBuilder.Entity<AppRole>().HasData(SeedDataIdentity.Roles);
        modelBuilder.Entity<UserRoleMap>().HasData(SeedDataIdentity.UserRolMaps);
        modelBuilder.Entity<EntitySubscriptionSetting>().HasData(SeedDataIdentity.UserEntityMaps);
        modelBuilder.Entity<FeatureRoleMap>().HasData(SeedDataIdentity.FeatureRoleMaps);
        modelBuilder.Entity<FeatureEndpointMap>().HasData(SeedDataIdentity.FeatureEndpointMaps);

        // Workflow
        modelBuilder.Entity<HierarchyNode>().HasData(SeedDataWorkFlow.HierarchyNodes);
        modelBuilder.Entity<ApprovalHierarchy>().HasData(SeedDataWorkFlow.ApprovalHierarchies);
        modelBuilder.Entity<ActionGroup>().HasData(SeedDataWorkFlow.ActionGroups);
        modelBuilder.Entity<WorkFlowStatus>().HasData(SeedDataWorkFlow.WorkFlowStatus);
        modelBuilder.Entity<WorkFlow>().HasData(SeedDataWorkFlow.WorkFlows);
        modelBuilder.Entity<WorkFlowStep>().HasData(SeedDataWorkFlow.WorkFlowSteps);
        modelBuilder.Entity<WorkFlowAction>().HasData(SeedDataWorkFlow.WorkFlowActions);

        // FAS
        modelBuilder.Entity<FinancialYear>().HasData(SeedDataAccounting.FinancialYears);
        modelBuilder.Entity<AccountHeadTypes>().HasData(SeedDataAccounting.AccountHeadTypes);
        modelBuilder.Entity<AccountSubHeadTypes>().HasData(SeedDataAccounting.AccountSubHeadTypes);
        modelBuilder.Entity<TransactionHead>().HasData(SeedDataAccounting.TransactionHeads);

        // Inventory
        modelBuilder.Entity<Company>().HasData(SeedDataInventory.Companies);
        modelBuilder.Entity<Branch>().HasData(SeedDataInventory.Branches);
        modelBuilder.Entity<Warehouse>().HasData(SeedDataInventory.Warehouses);
        modelBuilder.Entity<UnitOfMeasurement>().HasData(SeedDataInventory.UnitOfMeasurements);
        modelBuilder.Entity<ProductCategory>().HasData(SeedDataInventory.ProductCategories);
        modelBuilder.Entity<ProductBrand>().HasData(SeedDataInventory.ProductBrands);

        //HRM
        modelBuilder.Entity<Department>().HasData(SeedDataHRM.Departments);
        modelBuilder.Entity<Designation>().HasData(SeedDataHRM.Designations);
        modelBuilder.Entity<Employee>().HasData(SeedDataHRM.Employees);

        //CRM
        modelBuilder.Entity<CustomerCategory>().HasData(SeedDataCRM.CustomerCategories);
        modelBuilder.Entity<Customer>().HasData(SeedDataCRM.Customers);

    }
}
