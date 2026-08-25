using Application.DataModel.SeeDatas;
using Base.Domain.Entities.Accounting;
using Base.Domain.Entities.BlobModule;
using Base.Domain.Entities.Company;
using Base.Domain.Entities.CRM;
using Base.Domain.Entities.HRM;
using Base.Domain.Entities.Identity;
using Base.Domain.Entities.InventoryManagement;
using Base.Domain.Entities.System;
using Base.Domain.Entities.Workflows;
using Base.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Application.DataModel.Context;

public class ApplicationDbContext
    : IdentityDbContext<
        AppUser,
        AppRole,
        string,
        IdentityUserClaim<string>,
        UserRoleMap,
        IdentityUserLogin<string>,
        IdentityRoleClaim<string>,
        IdentityUserToken<string>
    >
{
    private readonly ConnectionStrings _connectionString;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        IOptions<ConnectionStrings> connectionString
    )
        : base(options)
    {
        _connectionString = connectionString.Value;
    }

    public ApplicationDbContext(IOptions<ConnectionStrings> connectionString)
    {
        _connectionString = connectionString.Value;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder
            .UseLoggerFactory(LoggerFactory.Create(builder => builder.AddDebug()))
            .UseSqlServer(_connectionString.DatabaseConnectionString);

        optionsBuilder.EnableSensitiveDataLogging();

        base.OnConfiguring(optionsBuilder);
    }

    //System
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<BlobFile> BlobFiles { get; set; }
    public DbSet<GlobalID> GlobalIDs { get; set; }
    public DbSet<IDGenScheme> IdGenSchemes { get; set; }
    public DbSet<FileUpload> FileUploads { get; set; }
    public DbSet<OrganizationUsageStatistics> OrganizationUsageStatistics { get; set; }
    public DbSet<EntitySubscriptionSetting> EntitySubscriptionSettings { get; set; }

    //Permission
    public DbSet<AppModule> AppModules { get; set; }
    public DbSet<AppFeature> AppFeatures { get; set; }
    public DbSet<FeatureModuleMap> FeatureModuleMaps { get; set; }

    public DbSet<Organization> Organizations { get; set; }
    public DbSet<OrganizationSetting> OrganizationSettings { get; set; }
    public DbSet<OrganizationScheduleGenerationRule> OrganizationPaymentRules { get; set; }
    public DbSet<OrganizationFeatureMap> OrganizationFeatureMaps { get; set; }

    public DbSet<FeatureRoleMap> FeatureRoleMaps { get; set; }
    public DbSet<FeatureEndpointMap> FeatureEndpointMaps { get; set; }

    //System
    public DbSet<HierarchyNode> HierarchyNodes { get; set; }
    public DbSet<ApprovalHierarchy> ApprovalHierarchies { get; set; }
    public DbSet<ApprovalHierarchyUsers> ApprovalHierarchyUsersView { get; set; }
    public DbSet<WorkFlow> WorkFlow { get; set; }
    public DbSet<WorkFlowStep> WorkFlowSteps { get; set; }
    public DbSet<WorkFlowAction> WorkFlowActions { get; set; }
    public DbSet<WorkFlowStatus> WorkFlowStatus { get; set; }
    public DbSet<WorkFlowTransaction> WorkFlowTransactions { get; set; }

    //MasterData
    public DbSet<Dashboard> Dashboards { get; set; }
    public DbSet<DashboardDetail> DashboardDetails { get; set; }

    //FAS
    public DbSet<AccountHeadTypes> AccountHeadTypes { get; set; }
    public DbSet<AccountSubHeadTypes> AccountSubHeadTypes { get; set; }
    public DbSet<FinancialYear> FinancialYears { get; set; }
    public DbSet<TransactionHead> TransactionHeads { get; set; }
    public DbSet<Voucher> Vouchers { get; set; }
    public DbSet<VoucherItem> VoucherItems { get; set; }

    //Transactions
    public DbSet<PaymentTransaction> PaymentTransactions { get; set; }

    // Inventory Management
    public DbSet<Company> Companies { get; set; }
    public DbSet<Branch> Branches { get; set; }
    public DbSet<Warehouse> Warehouses { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<UnitOfMeasurement> UnitOfMeasurements { get; set; }
    public DbSet<ProductCategory> ProductCategories { get; set; }
    public DbSet<ProductBrand> ProductBrands { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<PurchaseOrder> PurchaseOrders { get; set; }
    public DbSet<PurchaseOrderDetail> PurchaseOrderDetails { get; set; }
    public DbSet<SalesOrder> SalesOrders { get; set; }
    public DbSet<SalesOrderDetail> SalesOrderDetails { get; set; }
    public DbSet<ReturnOrder> ReturnOrders { get; set; }
    public DbSet<ReturnOrderDetail> ReturnOrderDetails { get; set; }

    //HRM
    public DbSet<Department> Departments { get; set; }
    public DbSet<Designation> Designations { get; set; }
    public DbSet<Employee> Employees { get; set; }

    // CRM
    public DbSet<CustomerCategory> CustomerCategories { get; set; }
    public DbSet<Customer> Customers { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<RetVal<int>>().HasNoKey().ToView(null);
        modelBuilder.Entity<RetVal<string>>().HasNoKey().ToView(null);

        modelBuilder.Entity<UserRoleMap>(entity =>
        {
            entity
                .HasOne(d => d.User)
                .WithMany(p => p.UserRoles)
                .HasForeignKey(nameof(UserRoleMap.UserId))
                .OnDelete(DeleteBehavior.Restrict); // Change from Cascade to Restrict or NoAction

            entity
                .HasOne(d => d.Role)
                .WithMany(p => p.UserRoleMaps)
                .HasForeignKey(nameof(UserRoleMap.RoleId));
            //entity.HasKey(nameof(UserRole.Id));
        });

        modelBuilder
            .Entity<IDGenScheme>()
            .Property(e => e.ModuleID)
            .HasConversion(
                v => v.ToString(), // Convert enum to string for storage
                v => (ModuleTypeEnum)Enum.Parse(typeof(ModuleTypeEnum), v, true)
            ); // Convert string to enum when retrieved

        modelBuilder
            .Entity<IDGenScheme>()
            .Property(e => e.InitializePeriod)
            .HasConversion(
                v => v.ToString(), // Convert enum to string for storage
                v => (IDInitializePeriodEnum)Enum.Parse(typeof(IDInitializePeriodEnum), v, true)
            ); // Convert string to enum when retrieved

        //ConfigureEnumProperties<IDGenScheme>(modelBuilder);

        modelBuilder
            .Entity<PaymentTransaction>()
            .HasOne(p => p.Organization)
            .WithMany()
            .HasForeignKey(p => p.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict); // or .NoAction

        modelBuilder.Seed();
    }

    // Apply conversion for enum properties
    //public static void ConfigureEnumProperties<TEntity>(ModelBuilder modelBuilder) where TEntity : class
    //{
    //    var enumProperties = typeof(TEntity)
    //        .GetProperties()
    //        .Where(p => p.PropertyType.IsEnum);

    //    foreach (var property in enumProperties)
    //    {
    //        modelBuilder.Entity<TEntity>()
    //            .Property(property.Name)
    //            .HasConversion(
    //                v => v.ToString(),
    //                v => (YourEnum)Enum.Parse(typeof(YourEnum), v)
    //            );
    //    }
    //}
}
