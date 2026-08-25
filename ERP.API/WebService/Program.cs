using Accounting.Application.Commands.AccountsHeadTypes;
using Accounting.Application.Commands.AccountsSubHeadTypes;
using Accounting.Application.Commands.DR;
using Accounting.Application.Commands.FinancialYear;
using Accounting.Application.Commands.JV;
using Accounting.Application.Commands.TransactionHead;
using Accounting.Application.Commands.Vouchers.CR;
using Accounting.Application.DTOs.Requests;
using Accounting.Application.Queries.AccountsHeadTypes;
using Accounting.Application.Queries.AccountsSubHeadTypes;
using Accounting.Application.Queries.CR;
using Accounting.Application.Queries.DR;
using Accounting.Application.Queries.FinancialYear;
using Accounting.Application.Queries.JV;
using Accounting.Application.Queries.TransactionHead;
using Accounting.Application.Repositories.Interfaces;
using Accounting.Application.Services;
using Accounting.Application.Services.Interfaces;
using Accounting.Application.Validators;
using Accounting.Infrastructure.Persistence;
using Application.DataModel.Context;
using Base.Application.Attributes;
using Base.Application.Commands;
using Base.Application.Extensions;
using Base.Application.Helpers;
using Base.Application.Helpers.Interfaces;
using Base.Application.Mapper;
using Base.Application.Providers;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Application.Services;
using Base.Application.Services.Interfaces;
using Base.Domain.Entities.Identity;
using Base.Domain.Entities.System;
using Base.Infrastructure.Repositories;
using Base.Presentation.Handlers;
using Base.Shared.Constants;
using FluentValidation;
using Identity.Application.Commands.Authentication;
using Identity.Application.Mapper;
using Identity.Application.Middlewares;
using Identity.Application.Queries.Organizations;
using Identity.Application.Repositories.Interfaces;
using Identity.Application.Services;
using Identity.Application.Services.Interfaces;
using Identity.Infrastructure.Persistence;
using InventoryManagement.Application.Commands.Products;
using InventoryManagement.Application.Commands.PurchaseOrderDetails;
using InventoryManagement.Application.Commands.SalesOrderDetails;
using InventoryManagement.Application.Helpers;
using InventoryManagement.Application.Helpers.Interfaces;
using InventoryManagement.Application.Mapper;
using InventoryManagement.Application.Repositories.Interfaces;
using InventoryManagement.Application.Services.IImplementations;
using InventoryManagement.Application.Services.IServices;
using InventoryManagement.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Reporting.Application.Queries;
using Reporting.Application.Queries.AvailableStockQueries;
using Reporting.Application.Queries.PurchaseQueries;
using Reporting.Application.Queries.SalesQueries;
using Reporting.Application.Services;
using Reporting.Application.Services.Interface;
using Reporting.Presentation.Controllers;
using Serilog;
using System.Reflection;
using System.Text.Json.Serialization;

public static class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

#if DEBUG
        builder.Services.AddHttpLogging(options =>
        {
            options.LoggingFields = Microsoft.AspNetCore.HttpLogging.HttpLoggingFields.Request;
        });
#endif

        builder.Services.AddCors(options =>
        {
#if DEBUG
            options.AddPolicy(
                "CorsPolicy",
                policy =>
                {
                    policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
                }
            );
#else
            options.AddPolicy(
                "CorsPolicy",
                policy =>
                {
                    policy
                        .WithOrigins("http://localhost:4200", "http://104.234.134.200")
                        .SetIsOriginAllowedToAllowWildcardSubdomains()
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                }
            );
#endif
        });

        var connectionStringSection = builder.Configuration.GetSection(nameof(ConnectionStrings));
        builder.Services.Configure<ConnectionStrings>(connectionStringSection);
        var appSettingsSection = builder.Configuration.GetSection(nameof(AppSettings));
        builder.Services.Configure<AppSettings>(appSettingsSection);

        // Add http context accessor
        builder.Services.AddHttpContextAccessor();

        // Identity
        builder.Services.AddDbContext<ApplicationDbContext>(
            (serviceProvider, options) =>
            {
                var interceptor = serviceProvider.GetRequiredService<AuditTrailInterceptor>();
                options
                    .UseSqlServer(
                        builder.Configuration.GetConnectionString("DatabaseConnectionString")
                    )
                    .AddInterceptors(interceptor);
            }
        );

        builder
            .Services.AddIdentity<AppUser, AppRole>()
            .AddUserManager<UserManager<AppUser>>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        builder.Services.AddRazorPages();

        builder.Services.Configure<IdentityOptions>(options =>
        {
            // Password settings.
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequireUppercase = true;
            options.Password.RequiredLength = 6;
            options.Password.RequiredUniqueChars = 1;

            // Lockout settings.
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.AllowedForNewUsers = true;

            // User settings.
            options.User.AllowedUserNameCharacters =
                "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
            options.User.RequireUniqueEmail = false;
        });

        builder.Services.ConfigureApplicationCookie(options =>
        {
            // Cookie settings
            options.Cookie.HttpOnly = true;
            options.ExpireTimeSpan = TimeSpan.FromMinutes(5);

            options.LoginPath = "/Identity/Account/Login";
            options.AccessDeniedPath = "/Identity/Account/AccessDenied";
            options.SlidingExpiration = true;
        });

        // AutoMapperProfile
        builder.Services.AddAutoMapper(typeof(BaseAutoMapperProfile).Assembly);
        builder.Services.AddAutoMapper(typeof(IdentityAutoMapperProfile).Assembly);
        builder.Services.AddAutoMapper(typeof(MasterDataAutoMapperProfile).Assembly);

        // Add providers
        builder.Services.AddProviders<
            IAuthenticationContextProvider,
            AuthenticationContextProvider
        >(true);
        builder.Services.AddScoped<AuditTrailInterceptor>();

        // Generic handlers
        builder.Services.AddScoped(typeof(GenericFileUploadsCommandHandler));

        // Add mediator - REGISTER ALL ASSEMBLIES
        builder.Services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssemblies(
                typeof(GenericFileUploadCommand).GetTypeInfo().Assembly,
                typeof(AuthenticateCommand).GetTypeInfo().Assembly,
                typeof(CreateProductCommand).GetTypeInfo().Assembly,
                typeof(ReportQuery).GetTypeInfo().Assembly,
                typeof(CreateAccountsHeadTypesCommand).GetTypeInfo().Assembly,
                typeof(GetAccountsSubHeadTypesQuery).GetTypeInfo().Assembly,
                typeof(GetFinancialYearsQuery).GetTypeInfo().Assembly,
                typeof(GetTransactionHeadsQuery).GetTypeInfo().Assembly,
                // Add CR voucher assembly
                typeof(AddCRVoucherCommand).GetTypeInfo().Assembly,
                typeof(UpdateCRVoucherCommand).GetTypeInfo().Assembly,
                typeof(DeleteCRVoucherCommand).GetTypeInfo().Assembly
            )
        );

        // ============================================================
        // ADD VALIDATORS - COMPLETE REGISTRATION
        // ============================================================

        // Generic validators
        builder.Services.AddValidators<GenericFileUploadCommandValidator>();
        builder.Services.AddValidators<AuthenticateCommandValidator>();
        builder.Services.AddValidators<CreateProductCommandValidator>();

        // CreateVoucherCommand Validator
        builder.Services.AddScoped<CreateVoucherCommandValidator>();

        // Reporting validators
        builder.Services.AddScoped<IValidator<ReportQuery>, ReportQueryValidator>();
        builder.Services.AddScoped<GetDateWiseProductPurchaseReportValidator>();
        builder.Services.AddScoped<GetSupplierDateWiseProductPurchaseReportValidator>();
        builder.Services.AddScoped<GetProductDateWisePurchaseReportValidator>();
        builder.Services.AddScoped<GetDateWiseProductSalesReportValidator>();
        builder.Services.AddScoped<GetSupplierDateWiseProductSalesReportValidator>();
        builder.Services.AddScoped<GetProductDateWiseSalesReportValidator>();
        builder.Services.AddScoped<GetCustomerDateWiseProductSalesReportValidator>();
        builder.Services.AddScoped<GetSalesmanDateWiseProductSalesReportValidator>();
        builder.Services.AddScoped<GetAvailableStockReportValidator>();
        builder.Services.AddScoped<GetLowStockAlertReportValidator>();
        builder.Services.AddScoped<GetProfitMarginReportValidator>();
        builder.Services.AddScoped<GetStockMovementReportValidator>();
        builder.Services.AddScoped<GetSupplierWiseAvailableStockReportValidator>();
        builder.Services.AddScoped<GetTopSellingProductsReportValidator>();
        builder.Services.AddScoped<GetWarehouseWiseAvailableStockReportValidator>();
        builder.Services.AddScoped<GetPurchaseSalesComparisonReportValidator>();
        builder.Services.AddScoped<GetPurchaseOrderReportValidator>();
        builder.Services.AddScoped<GetSalesOrderReportValidator>();

        // ============================================================
        // ACCOUNTING COMMAND VALIDATORS
        // ============================================================

        // Account Head Types
        builder.Services.AddScoped<CreateAccountsHeadTypesCommandValidator>();
        builder.Services.AddScoped<DeleteAccountsHeadTypeCommandValidator>();
        builder.Services.AddScoped<UpdateAccountsHeadTypeCommandValidator>();

        // Account Sub Head Types
        builder.Services.AddScoped<CreateAccountsSubHeadTypesValidator>();
        builder.Services.AddScoped<DeleteAccountsSubHeadTypeValidator>();
        builder.Services.AddScoped<UpdateAccountSubHeadTypeValidator>();

        // Financial Year
        builder.Services.AddScoped<CreateFinancialYearCommandValidator>();
        builder.Services.AddScoped<DeleteFinancialYearCommandValidator>();
        builder.Services.AddScoped<UpdateFinancialYearCommandValidator>();

        // Transaction Head
        builder.Services.AddScoped<CreateTransactionHeadValidator>();
        builder.Services.AddScoped<DeleteTransactionHeadValidator>();
        builder.Services.AddScoped<UpdateTransactionHeadValidator>();

        // DR Voucher
        builder.Services.AddScoped<DRCommandValidators>();
        builder.Services.AddScoped<DeleteDRVoucherCommandValidators>();

        // JV Voucher
        builder.Services.AddScoped<JVCommandValidators>();
        builder.Services.AddScoped<DeleteJVVoucherCommandValidators>();

        // CR Voucher
        builder.Services.AddScoped<AddCRVoucherCommandValidators>();
        builder.Services.AddScoped<DeleteCRVoucherCommandValidators>();
        builder.Services.AddScoped<UpdateCRVoucherCommandValidators>();

        // Voucher Item Validator (needed by AddCRVoucherCommandValidators)
        builder.Services.AddScoped<IValidator<VoucherItemRequest>, VoucherItemRequestValidator>();
        builder.Services.AddScoped<IValidator<AddCRVoucherCommand>, AddCRVoucherCommandValidators>();
        // ============================================================
        // ACCOUNTING QUERY VALIDATORS (ALL)
        // ============================================================

        // Account Head Types Queries
        builder.Services.AddScoped<GetAccountsHeadTypeValidators>();
        builder.Services.AddScoped<GetAccountsHeadTypesValidators>();

        // Account Sub Head Types Queries
        builder.Services.AddScoped<GetAccountsSubHeadTypesQueryValidators>();
        builder.Services.AddScoped<GetAccountSubHeadTypesByAccountsHeadQueryValidator>();
        builder.Services.AddScoped<GetAccountsSubHeadTypeQueryValidators>();

        // Financial Year Queries
        builder.Services.AddScoped<GetFinancialYearsQueryValidator>();
        builder.Services.AddScoped<GetFinancialYearQueryValidator>();

        // Transaction Head Queries
        builder.Services.AddScoped<GetTransactionHeadQueryValidator>();
        builder.Services.AddScoped<GetTransactionHeadsQueryValidator>();
        builder.Services.AddScoped<GetTransactionHeadTypesByAccountsHeadSubHeadQueryValidator>();

        // DR Queries
        builder.Services.AddScoped<GetDRQueryValidator>();
        builder.Services.AddScoped<GetDRsQueryValidator>();

        // JV Queries
        builder.Services.AddScoped<GetJVQueryValidator>();
        builder.Services.AddScoped<GetJVsQueryValidator>();

        // CR Queries
        builder.Services.AddScoped<GetCRByVoucherNoQueryValidator>();
        builder.Services.AddScoped<GetCRQueryValidator>();
        builder.Services.AddScoped<GetCRsQueryValidator>();

        // ============================================================
        // ADD MISSING SERVICES
        // ============================================================

        // Accounting Transaction Generator Service
        builder.Services.AddScoped<IAccountingTransactionGeneratorService, AccountingTransactionGeneratorService>();

        // ============================================================
        // END VALIDATORS & SERVICES
        // ============================================================

        // Add services
        builder.Services.AddSingleton<IAuthorizationHandler, AnonymousHandler>();
        builder.Services.AddSingleton<IAuthorizationHandler, AuthorizedHandler>();
        builder.Services.AddServices<ITokenGeneratorService, TokenGeneratorService>();
        builder.Services.AddServices<IStorageService, StorageService>();
        builder.Services.AddScoped(typeof(GenericGetOrganizationQueryHandler));
        builder.Services.AddScoped(typeof(GenericPurchaseOrderDetialsHandler));
        builder.Services.AddScoped(typeof(GenericSalesOrderDetialsHandler));
        builder.Services.AddScoped(typeof(UserService));
        builder.Services.AddScoped<IStockQueryService, StockQueryService>();
        builder.Services.AddServices<IReportService, ReportService>();

        // Add Helpers
        builder.Services.AddHelpers<
            IEntitySubscriptionSettingHelper,
            EntitySubscriptionSettingHelper
        >();
        builder.Services.AddHelpers<IOrganizationDataHelper, OrganizationDataHelper>();

        // Add repositories
        builder.Services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
        builder.Services.AddRepositories<IGenericRepository, GenericRepository>();
        builder.Services.AddRepositories<IAuthTokenRepository, AuthTokenRepository>();
        builder.Services.AddRepositories<IUploadFileRepository, UploadFileRepository>();
        builder.Services.AddRepositories<IAccountHeadTypesRepository, AccountHeadTypesRepository>();
        builder.Services.AddRepositories<ICompanyRepository, CompanyRepository>();
        builder.Services.AddRepositories<IBranchRepository, BranchRepository>();
        builder.Services.AddRepositories<
            IUnitOfMeasurementRepository,
            UnitOfMeasurementRepository
        >();
        builder.Services.AddRepositories<IProductBrandRepository, ProductBrandRepository>();
        builder.Services.AddRepositories<IProductCategoryRepository, ProductCategoryRepository>();
        builder.Services.AddRepositories<IProductRepository, ProductRepository>();
        builder.Services.AddRepositories<ISupplierRepository, SupplierRepository>();
        builder.Services.AddRepositories<IWarehouseRepository, WarehouseRepository>();
        builder.Services.AddRepositories<IPurchaseOrderRepository, PurchaseOrderRepository>();
        builder.Services.AddRepositories<IPurchaseOrderDetailRepository, PurchaseOrderDetailRepository>();
        builder.Services.AddRepositories<ISalesOrderRepository, SalesOrderRepository>();
        builder.Services.AddRepositories<ISalesOrderDetailRepository, SalesOrderDetailRepository>();
        builder.Services.AddRepositories<ICustomerCategoryRepository, CustomerCategoryRepository>();
        builder.Services.AddRepositories<ICustomerRepository, CustomerRepository>();
        builder.Services.AddRepositories<IDepartmentRepository, DepartmentRepository>();
        builder.Services.AddRepositories<IDesignationRepository, DesignationRepository>();
        builder.Services.AddRepositories<IEmployeeRepository, EmployeeRepository>();
        builder.Services.AddRepositories<IAccountHeadTypesRepository, AccountHeadTypesRepository>();
        builder.Services.AddRepositories<IAccountSubHeadTypesRepository, AccountSubHeadTypesRepository>();
        builder.Services.AddRepositories<ITransactionHeadRepository, TransactionHeadRepository>();
        builder.Services.AddRepositories<IFinancialYearRepository, FinancialYearRepository>();
        builder.Services.AddRepositories<IDRRepository, DRRepository>();
        builder.Services.AddRepositories<IJVRepository, JVRepository>();
        builder.Services.AddRepositories<ICRRepository, CRRepository>();

        builder.Services.AddMvc(mvc =>
        {
            mvc.Conventions.Add(new ControllerNameAttributeConvention());
        });

        // Add services to the container.
        builder
            .Services.AddControllers()
            .AddApplicationPart(typeof(ReportController).Assembly)
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNamingPolicy = null;
                options.JsonSerializerOptions.DefaultIgnoreCondition =
                    JsonIgnoreCondition.WhenWritingNull;
            });

        var environemntVariable = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");

        if (
            environemntVariable != null
            && CommonConstants.AllowedSwaggerEnvironments.Contains(environemntVariable)
        )
        {
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.AddServer(new OpenApiServer() { Url = builder.Configuration["ServerURL"] });
                options.SwaggerDoc("v1", new OpenApiInfo { Title = "Web Service", Version = "v1" });
                options.AddSecurityDefinition(
                    "Bearer",
                    new OpenApiSecurityScheme
                    {
                        In = ParameterLocation.Header,
                        Description = "Please enter a valid token",
                        Name = "Authorization",
                        Type = SecuritySchemeType.Http,
                        BearerFormat = "JWT",
                        Scheme = "Bearer",
                    }
                );
                options.AddSecurityRequirement(
                    new OpenApiSecurityRequirement
                    {
                        {
                            new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Type = ReferenceType.SecurityScheme,
                                    Id = "Bearer",
                                },
                            },
                            Array.Empty<string>()
                        },
                    }
                );
                options.SupportNonNullableReferenceTypes();
            });
        }

        // Add serilog
        var logger = new LoggerConfiguration()
            .ReadFrom.Configuration(builder.Configuration)
            .Enrich.FromLogContext()
            .CreateLogger();

#if !DEBUG
        builder.Logging.ClearProviders();
#endif

        builder.Logging.AddSerilog(logger);

        // App build
        var app = builder.Build();

        if (
            app.Environment.IsDevelopment()
            || CommonConstants.AllowedSwaggerEnvironments.Contains(environemntVariable)
        )
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

#if DEBUG
        app.UseHttpLogging();
#endif

        // Configure the HTTP request pipeline.
        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseCors("CorsPolicy");

        app.UseMiddleware<JwtMiddleware>(); // custom jwt auth middleware

        app.MapControllers();

        app.Run();
    }
}