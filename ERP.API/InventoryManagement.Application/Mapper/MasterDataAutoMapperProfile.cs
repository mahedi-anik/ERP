using AutoMapper;
using Base.Application.Commands;
using Base.Application.DTOs.Responses;
using Base.Domain.Entities.Company;
using Base.Domain.Entities.CRM;
using Base.Domain.Entities.HRM;
using Base.Domain.Entities.InventoryManagement;
using Base.Domain.Entities.System;
using InventoryManagement.Application.Commands.Branches;
using InventoryManagement.Application.Commands.Companies;
using InventoryManagement.Application.Commands.CustomerCategories;
using InventoryManagement.Application.Commands.Customers;
using InventoryManagement.Application.Commands.Departments;
using InventoryManagement.Application.Commands.Designations;
using InventoryManagement.Application.Commands.Employees;
using InventoryManagement.Application.Commands.ProductBrands;
using InventoryManagement.Application.Commands.ProductCategories;
using InventoryManagement.Application.Commands.Products;
using InventoryManagement.Application.Commands.PurchaseOrderDetails;
using InventoryManagement.Application.Commands.PurchaseOrders;
using InventoryManagement.Application.Commands.SalesOrderDetails;
using InventoryManagement.Application.Commands.SalesOrders;
using InventoryManagement.Application.Commands.Suppliers;
using InventoryManagement.Application.Commands.UnitOfMeasurements;
using InventoryManagement.Application.Commands.Warehouses;
using InventoryManagement.Application.DTOs.Response;

namespace InventoryManagement.Application.Mapper;

public class MasterDataAutoMapperProfile : Profile
{
    public MasterDataAutoMapperProfile()
    {
        CreateMap<FileUpload, FileUploadResponse>();
        CreateMap<GenericFileUploadBaseCommand, FileUpload>();
        CreateMap<GenericFileUploadCommand, FileUpload>();

        // Inventory Management specific mappings
        CreateMap<Company, CompanyResponse>();
        CreateMap<UpdateCompanyCommand, Company>();

        CreateMap<Branch, BranchResponse>()
            .ForMember(dest => dest.CompanyId, opt => opt.MapFrom(src => src.CompanyId))
            .ForMember(
                dest => dest.CompanyName,
                opt => opt.MapFrom(src => src.Company.CompanyName)
            );
        CreateMap<BranchResponse, Branch>()
            .ForMember(dest => dest.CompanyId, opt => opt.MapFrom(src => src.CompanyId));
        CreateMap<CreateBranchCommand, Branch>();
        CreateMap<UpdateBranchCommand, Branch>();

        CreateMap<UnitOfMeasurement, UnitOfMeasurementResponse>();
        CreateMap<CreateUnitOfMeasurementCommand, UnitOfMeasurement>();
        CreateMap<UpdateUnitOfMeasurementCommand, UnitOfMeasurement>();

        CreateMap<ProductBrand, ProductBrandResponse>();
        CreateMap<CreateProductBrandCommand, ProductBrand>();
        CreateMap<UpdateProductBrandCommand, ProductBrand>();

        CreateMap<ProductCategory, ProductCategoryResponse>();
        CreateMap<CreateProductCategoryCommand, ProductCategory>();
        CreateMap<UpdateProductCategoryCommand, ProductCategory>();

        CreateMap<Product, ProductResponse>()
            .ForMember(dest => dest.BranchId, opt => opt.MapFrom(src => src.BranchId))
            .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.Branch.BranchName))
            .ForMember(
                dest => dest.UnitMeasurementId,
                opt => opt.MapFrom(src => src.UnitMeasurementId)
            )
            .ForMember(
                dest => dest.MeasurementName,
                opt => opt.MapFrom(src => src.UnitOfMeasurement.MeasurementName)
            )
            .ForMember(
                dest => dest.ProductCategoryId,
                opt => opt.MapFrom(src => src.ProductCategoryId)
            )
            .ForMember(
                dest => dest.CategoryName,
                opt => opt.MapFrom(src => src.ProductCategory.CategoryName)
            )
            .ForMember(dest => dest.ProductBrandId, opt => opt.MapFrom(src => src.ProductBrandId))
            .ForMember(
                dest => dest.BrandName,
                opt => opt.MapFrom(src => src.ProductBrand.BrandName)
            )
            .ForMember(
                dest => dest.TransactionHeadId,
                opt => opt.MapFrom(src => src.TransactionHeadId)
            )
            .ForMember(
                dest => dest.TransactionHeadName,
                opt => opt.MapFrom(src => src.TransactionHead.TransactionHeadName)
            );
        CreateMap<ProductResponse, Product>()
            .ForMember(dest => dest.BranchId, opt => opt.MapFrom(src => src.BranchId))
            .ForMember(
                dest => dest.UnitMeasurementId,
                opt => opt.MapFrom(src => src.UnitMeasurementId)
            )
            .ForMember(
                dest => dest.ProductCategoryId,
                opt => opt.MapFrom(src => src.ProductCategoryId)
            )
            .ForMember(dest => dest.ProductBrandId, opt => opt.MapFrom(src => src.ProductBrandId))
            .ForMember(
                dest => dest.TransactionHeadId,
                opt => opt.MapFrom(src => src.TransactionHeadId)
            );
        CreateMap<CreateProductCommand, Product>();
        CreateMap<UpdateProductCommand, Product>();

        CreateMap<Supplier, SupplierResponse>()
            .ForMember(dest => dest.BranchId, opt => opt.MapFrom(src => src.BranchId))
            .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.Branch.BranchName))
            .ForMember(
                dest => dest.TransactionHeadId,
                opt => opt.MapFrom(src => src.TransactionHeadId)
            )
            .ForMember(
                dest => dest.TransactionHeadName,
                opt => opt.MapFrom(src => src.TransactionHead.TransactionHeadName)
            );
        CreateMap<SupplierResponse, Supplier>()
            .ForMember(dest => dest.BranchId, opt => opt.MapFrom(src => src.BranchId))
            .ForMember(
                dest => dest.TransactionHeadId,
                opt => opt.MapFrom(src => src.TransactionHeadId)
            );
        CreateMap<CreateSupplierCommand, Supplier>();
        CreateMap<UpdateSupplierCommand, Supplier>();

        CreateMap<Warehouse, WarehouseResponse>()
            .ForMember(dest => dest.BranchId, opt => opt.MapFrom(src => src.BranchId))
            .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.Branch.BranchName));
        CreateMap<WarehouseResponse, Supplier>()
            .ForMember(dest => dest.BranchId, opt => opt.MapFrom(src => src.BranchId));
        CreateMap<CreateWarehouseCommand, Warehouse>();
        CreateMap<UpdateWarehouseCommand, Warehouse>();

        CreateMap<PurchaseOrder, PurchaseOrderResponse>()
            .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.Branch != null ? src.Branch.BranchName : null))
            .ForMember(dest => dest.SupplierName, opt => opt.MapFrom(src => src.Supplier != null ? src.Supplier.SupplierName : null))
            .ForMember(dest => dest.WarehouseName, opt => opt.MapFrom(src => src.Warehouse != null ? src.Warehouse.WarehouseName : null))
            .ForMember(dest => dest.PurchaseOrderDetails, opt => opt.MapFrom(src => src.PurchaseOrderDetails));

        CreateMap<PurchaseOrder, PurchaseOrderResponse>()
            .ForMember(dest => dest.BranchId, opt => opt.MapFrom(src => src.BranchId))
            .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.Branch != null ? src.Branch.BranchName : null))
            .ForMember(dest => dest.SupplierId, opt => opt.MapFrom(src => src.SupplierId))
            .ForMember(dest => dest.SupplierName, opt => opt.MapFrom(src => src.Supplier != null ? src.Supplier.SupplierName : null))
            .ForMember(dest => dest.WarehouseId, opt => opt.MapFrom(src => src.WarehouseId))
            .ForMember(dest => dest.WarehouseName, opt => opt.MapFrom(src => src.Warehouse != null ? src.Warehouse.WarehouseName : null))
            .ForMember(dest => dest.PurchaseOrderDetails, opt => opt.MapFrom(src => src.PurchaseOrderDetails != null ? src.PurchaseOrderDetails : new List<PurchaseOrderDetail>()));

        CreateMap<PurchaseOrderDetail, PurchaseOrderDetailResponse>()
            .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId))
            .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product != null ? src.Product.ProductName : null))
            .ForMember(dest => dest.UnitPrice, opt => opt.MapFrom(src => src.UnitPrice ?? 0))
            .ForMember(dest => dest.TotalPrice, opt => opt.MapFrom(src => src.TotalPrice ?? 0))
            .ForMember(dest => dest.UnitVAT, opt => opt.MapFrom(src => src.UnitVAT ?? 0))
            .ForMember(dest => dest.TotalVAT, opt => opt.MapFrom(src => src.TotalVAT ?? 0));
        CreateMap<List<PurchaseOrderDetail>, List<PurchaseOrderDetailResponse>>()
            .ConvertUsing((src, dest, context) =>
                src?.Select(context.Mapper.Map<PurchaseOrderDetailResponse>).ToList() ?? new List<PurchaseOrderDetailResponse>());
        CreateMap<CreatePurchaseOrderCommand, PurchaseOrder>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.PurchaseOrderDetails, opt => opt.Ignore())
            .ForMember(dest => dest.Branch, opt => opt.Ignore())
            .ForMember(dest => dest.Supplier, opt => opt.Ignore())
            .ForMember(dest => dest.Warehouse, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore());
        CreateMap<UpdatePurchaseOrderCommand, PurchaseOrder>()
            .ForMember(dest => dest.PurchaseOrderDetails, opt => opt.Ignore())
            .ForMember(dest => dest.Branch, opt => opt.Ignore())
            .ForMember(dest => dest.Supplier, opt => opt.Ignore())
            .ForMember(dest => dest.Warehouse, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore());
        CreateMap<CreatePurchaseOrderDetailCommand, PurchaseOrderDetail>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.PurchaseOrderId, opt => opt.Ignore())
            .ForMember(dest => dest.PurchaseOrder, opt => opt.Ignore())
            .ForMember(dest => dest.Product, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.UnitPrice, opt => opt.MapFrom(src => src.UnitPrice ?? 0))
            .ForMember(dest => dest.TotalPrice, opt => opt.MapFrom(src => src.TotalPrice ?? 0))
            .ForMember(dest => dest.UnitVAT, opt => opt.MapFrom(src => src.UnitVAT ?? 0))
            .ForMember(dest => dest.TotalVAT, opt => opt.MapFrom(src => src.TotalVAT ?? 0));


        CreateMap<SalesOrder, SalesOrderResponse>()
            .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.Branch != null ? src.Branch.BranchName : null))
            .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.Customer != null ? src.Customer.CustomerName : null))
            .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.Employee != null ? src.Employee.EmployeeName : null))
            .ForMember(dest => dest.SalesOrderDetails, opt => opt.MapFrom(src => src.SalesOrderDetails != null ? src.SalesOrderDetails : new List<SalesOrderDetail>()));
        CreateMap<SalesOrderDetail, SalesOrderDetailResponse>()
            .ForMember(dest => dest.SupplierName, opt => opt.MapFrom(src => src.Supplier != null ? src.Supplier.SupplierName : null))
            .ForMember(dest => dest.WarehouseName, opt => opt.MapFrom(src => src.Warehouse != null ? src.Warehouse.WarehouseName : null))
            .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product != null ? src.Product.ProductName : null));
        CreateMap<CreateSalesOrderCommand, SalesOrder>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.SalesOrderDetails, opt => opt.Ignore())
            .ForMember(dest => dest.Branch, opt => opt.Ignore())
            .ForMember(dest => dest.Customer, opt => opt.Ignore())
            .ForMember(dest => dest.Employee, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore());
        CreateMap<UpdateSalesOrderCommand, SalesOrder>()
            .ForMember(dest => dest.SalesOrderDetails, opt => opt.Ignore())
            .ForMember(dest => dest.Branch, opt => opt.Ignore())
            .ForMember(dest => dest.Customer, opt => opt.Ignore())
            .ForMember(dest => dest.Employee, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore());
        CreateMap<CreateSalesOrderDetailCommand, SalesOrderDetail>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.SalesOrderId, opt => opt.Ignore())
            .ForMember(dest => dest.SalesOrder, opt => opt.Ignore())
            .ForMember(dest => dest.Supplier, opt => opt.Ignore())
            .ForMember(dest => dest.Warehouse, opt => opt.Ignore())
            .ForMember(dest => dest.Product, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.UnitVAT, opt => opt.MapFrom(src => src.UnitVAT ?? 0));


        // HRM 
        CreateMap<Department, DepartmentResponse>();
        CreateMap<CreateDepartmentCommand, Department>();
        CreateMap<UpdateDepartmentCommand, Department>();

        CreateMap<Designation, DesignationResponse>()
            .ForMember(dest => dest.DepartmentId, opt => opt.MapFrom(src => src.DepartmentId))
          .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department.DepartmentName));
        CreateMap<DesignationResponse, Designation>()
           .ForMember(dest => dest.DepartmentId, opt => opt.MapFrom(src => src.DepartmentId));

        CreateMap<CreateDesignationCommand, Designation>();
        CreateMap<UpdateDesignationCommand, Designation>();

        CreateMap<Employee, EmployeeResponse>()
          .ForMember(dest => dest.BranchId, opt => opt.MapFrom(src => src.BranchId))
          .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.Branch.BranchName))
          .ForMember(dest => dest.DepartmentId, opt => opt.MapFrom(src => src.DepartmentId))
          .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department.DepartmentName))
          .ForMember(dest => dest.DesignationId, opt => opt.MapFrom(src => src.DesignationId))
          .ForMember(dest => dest.DesignationName, opt => opt.MapFrom(src => src.Designation.DesignationName))
          .ForMember(dest => dest.TransactionHeadId, opt => opt.MapFrom(src => src.TransactionHeadId))
          .ForMember(dest => dest.TransactionHeadName, opt => opt.MapFrom(src => src.TransactionHead.TransactionHeadName));
        CreateMap<EmployeeResponse, Employee>()
            .ForMember(dest => dest.BranchId, opt => opt.MapFrom(src => src.BranchId))
            .ForMember(dest => dest.DepartmentId, opt => opt.MapFrom(src => src.DepartmentId))
            .ForMember(dest => dest.DesignationId, opt => opt.MapFrom(src => src.DesignationId))
            .ForMember(dest => dest.TransactionHeadId, opt => opt.MapFrom(src => src.TransactionHeadId));
        CreateMap<CreateEmployeeCommand, Employee>();
        CreateMap<UpdateEmployeeCommand, Employee>();

        // CRM 
        CreateMap<CustomerCategory, CustomerCategoryResponse>();
        CreateMap<CreateCustomerCategoryCommand, CustomerCategory>();
        CreateMap<UpdateCustomerCategoryCommand, CustomerCategory>();

        CreateMap<Customer, CustomerResponse>()
            .ForMember(dest => dest.BranchId, opt => opt.MapFrom(src => src.BranchId))
            .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.Branch.BranchName))
            .ForMember(dest => dest.CustomerCategoryId, opt => opt.MapFrom(src => src.CustomerCategoryId))
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.CustomerCategory.CategoryName))
            .ForMember(dest => dest.TransactionHeadId, opt => opt.MapFrom(src => src.TransactionHeadId))
            .ForMember(dest => dest.TransactionHeadName, opt => opt.MapFrom(src => src.TransactionHead.TransactionHeadName));
        CreateMap<CustomerResponse, Customer>()
            .ForMember(dest => dest.BranchId, opt => opt.MapFrom(src => src.BranchId))
            .ForMember(dest => dest.CustomerCategoryId, opt => opt.MapFrom(src => src.CustomerCategoryId))
            .ForMember(dest => dest.TransactionHeadId, opt => opt.MapFrom(src => src.TransactionHeadId));
        CreateMap<CreateCustomerCommand, Customer>();
        CreateMap<UpdateCustomerCommand, Customer>();

    }
}
