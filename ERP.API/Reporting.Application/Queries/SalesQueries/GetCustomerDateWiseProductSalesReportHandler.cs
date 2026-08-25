using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Application.Utilities;
using Base.Domain.Entities.Company;
using Base.Domain.Entities.CRM;
using Base.Domain.Entities.InventoryManagement;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Reporting.Application.Constants;
using Reporting.Application.DTOs.Responses;
using Reporting.Application.Services.Interface;
using Reporting.Application.Utility;
using System.Data;

namespace Reporting.Application.Queries.SalesQueries;

public class GetCustomerDateWiseProductSalesReportHandler(
    ILogger<GetCustomerDateWiseProductSalesReportHandler> logger,
    GetCustomerDateWiseProductSalesReportValidator validator,
    IAuthenticationContextProvider authenticationContext,
    IReportService reportService,
    IBaseRepository<SalesOrder> salesOrderRepository,
    IBaseRepository<SalesOrderDetail> salesOrderDetailRepository,
    IBaseRepository<Product> productRepository,
    IBaseRepository<Supplier> supplierRepository,
    IBaseRepository<Customer> customerRepository,
    IBaseRepository<Branch> branchRepository,
    IBaseRepository<Warehouse> warehouseRepository
) : IRequestHandler<GetCustomerDateWiseProductSalesReportQuery, QueryRecordResponse<FileResponse>>
{
    private readonly ILogger<GetCustomerDateWiseProductSalesReportHandler> _logger = logger;
    private readonly GetCustomerDateWiseProductSalesReportValidator _validator = validator;
    private readonly IReportService _reportService = reportService;
    private readonly IAuthenticationContextProvider _authenticationContextProvider = authenticationContext;

    private readonly IBaseRepository<SalesOrder> _salesOrderRepository = salesOrderRepository;
    private readonly IBaseRepository<SalesOrderDetail> _salesOrderDetailRepository = salesOrderDetailRepository;
    private readonly IBaseRepository<Product> _productRepository = productRepository;
    private readonly IBaseRepository<Supplier> _supplierRepository = supplierRepository;
    private readonly IBaseRepository<Customer> _customerRepository = customerRepository;
    private readonly IBaseRepository<Branch> _branchRepository = branchRepository;
    private readonly IBaseRepository<Warehouse> _warehouseRepository = warehouseRepository;

    public async Task<QueryRecordResponse<FileResponse>> Handle(
        GetCustomerDateWiseProductSalesReportQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = _authenticationContextProvider.GetAuthenticationContext();

            var dataSources = await PrepareDataSources(request, cancellationToken);

            var reportFileByte = _reportService.GenerateReportAsync(
                new(
                    ReportName: ReportConstant.CustomerDateWiseProductSalesReport,
                    ReportType: request.ReportType,
                    lang: null,
                    ReportParameters: await GetReportParameters(request, cancellationToken),
                    DataSources: dataSources
                ));

            var fileResponse = new FileResponse
            {
                ReportName = ReportNameBuilderUtility.GetReportName(
                    $"CustomerDateWiseProductSalesReport_{request.FromDate:yyyyMMdd}_{request.ToDate:yyyyMMdd}",
                    request.ReportType),
                ReportType = request.ReportType.ToString(),
                Bytes = reportFileByte
            };

            return QueryRecordResponse<FileResponse>.BuildSuccessResponse(
                fileResponse, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating Customer Date Wise Product Sales Report");
            return QueryRecordResponse<FileResponse>.BuildErrorResponse(
                ex.Message, _authenticationContextProvider.GetAuthenticationContext().RequestUri);
        }
    }

    private async Task<Dictionary<string, DataTable>> PrepareDataSources(
        GetCustomerDateWiseProductSalesReportQuery request,
        CancellationToken cancellationToken)
    {
        var fromDateTime = request.FromDate.ToDateTime(TimeOnly.MinValue);
        var toDateTime = request.ToDate.ToDateTime(TimeOnly.MaxValue);

        // Main query with all necessary Includes (Eager Loading)
        var query = _salesOrderRepository.GetAsQueryable(
            filter: po => po.OrderDate >= fromDateTime && po.OrderDate <= toDateTime);

        if (!string.IsNullOrEmpty(request.BranchId))
            query = query.Where(po => po.BranchId == request.BranchId);

        if (!string.IsNullOrEmpty(request.CustomerId))
            query = query.Where(po => po.CustomerId == request.CustomerId);

        // Eager load everything needed in ONE database roundtrip
        var salesOrders = await query
            .Include(po => po.SalesOrderDetails)
                .ThenInclude(detail => detail.Supplier)
            .Include(po => po.SalesOrderDetails)
                .ThenInclude(detail => detail.Warehouse)
            .Include(po => po.SalesOrderDetails)
                .ThenInclude(detail => detail.Product)
            .Include(po => po.Customer)
            .Include(po => po.Branch)
            .Include(po => po.Employee)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var salesDetails = new List<SalesOrderDetailResponse>();

        foreach (var order in salesOrders)
        {
            foreach (var detail in order.SalesOrderDetails ?? Enumerable.Empty<SalesOrderDetail>())
            {
                salesDetails.Add(new SalesOrderDetailResponse
                {
                    OrderDate = order.OrderDate,
                    InvoiceNo = order.InvoiceNo ?? "N/A",
                    SupplierName = detail.Supplier?.SupplierName ?? "N/A",
                    BranchName = order.Branch?.BranchName ?? "N/A",
                    WarehouseName = detail.Warehouse?.WarehouseName ?? "N/A",
                    SalesmanName = order.Employee?.EmployeeName ?? "N/A",
                    CustomerName = order.Customer?.CustomerName ?? "N/A",
                    ProductCode = detail.Product?.Code ?? "N/A",
                    ProductName = detail.Product?.ProductName ?? "N/A",
                    Quantity = detail.Quantity,
                    UnitPrice = detail.UnitPrice,
                    TotalPrice = detail.TotalPrice,
                    UnitVAT = detail.UnitVAT ?? 0,
                    TotalVAT = detail.TotalVAT,
                    Discount = detail.Discount,
                    TotalDiscount = order.TotalDiscount
                });
            }
        }

        var salesDetailsDataTable = salesDetails.Any()
            ? DataTableUtility.ToDataTable(salesDetails)
            : new DataTable("SalesOrder");

        return new Dictionary<string, DataTable>
        {
            { "SalesOrder", salesDetailsDataTable }
        };
    }

    private async Task<Dictionary<string, string>> GetReportParameters(
        GetCustomerDateWiseProductSalesReportQuery request,
        CancellationToken cancellationToken)
    {
        var fromDateTime = request.FromDate.ToDateTime(TimeOnly.MinValue);
        var toDateTime = request.ToDate.ToDateTime(TimeOnly.MaxValue);

        // Build base query with filters
        var baseQuery = _salesOrderRepository.GetAsQueryable(
            filter: po => po.OrderDate >= fromDateTime && po.OrderDate <= toDateTime);

        if (!string.IsNullOrEmpty(request.BranchId))
            baseQuery = baseQuery.Where(po => po.BranchId == request.BranchId);

        decimal totalSalesAmount = 0;
        decimal totalDiscountAmount = 0;
        int totalSalesOrders = 0;
        int totalItemsSales = 0;

        if (!string.IsNullOrEmpty(request.CustomerId))
        {
            // Customer-wise aggregation - fetch orders first
            var customerOrders = await baseQuery
                .Where(po => po.CustomerId == request.CustomerId)
                .ToListAsync(cancellationToken);

            totalSalesAmount = customerOrders.Sum(po => po.TotalAmount);
            totalDiscountAmount = customerOrders.Sum(po => po.TotalDiscount);
            totalSalesOrders = customerOrders.Count;

            // Get total items sold for this customer
            var customerOrderIds = customerOrders.Select(po => po.Id).ToList();
            totalItemsSales = await _salesOrderDetailRepository
                .GetAsQueryable()
                .Where(d => customerOrderIds.Contains(d.SalesOrderId))
                .SumAsync(d => d.Quantity, cancellationToken);
        }
        else
        {
            // All customers aggregation - fetch orders first
            var allOrders = await baseQuery.ToListAsync(cancellationToken);

            totalSalesAmount = allOrders.Sum(po => po.TotalAmount);
            totalDiscountAmount = allOrders.Sum(po => po.TotalDiscount);
            totalSalesOrders = allOrders.Count;

            // Get total items sold across all customers
            var allOrderIds = allOrders.Select(po => po.Id).ToList();
            totalItemsSales = await _salesOrderDetailRepository
                .GetAsQueryable()
                .Where(d => allOrderIds.Contains(d.SalesOrderId))
                .SumAsync(d => d.Quantity, cancellationToken);
        }

        // Branch Name
        string branchName = "All Branches";
        if (!string.IsNullOrEmpty(request.BranchId))
        {
            var branch = await _branchRepository.FindAsync(request.BranchId);
            branchName = branch?.BranchName ?? request.BranchId;
        }

        // Customer Name
        string customerName = "All Customers";
        if (!string.IsNullOrEmpty(request.CustomerId))
        {
            var customer = await _customerRepository.FindAsync(request.CustomerId);
            customerName = customer?.CustomerName ?? request.CustomerId;
        }

        return new Dictionary<string, string>
        {
            { "FromDate", request.FromDate.ToString("dd/MM/yyyy") },
            { "ToDate", request.ToDate.ToString("dd/MM/yyyy") },
            { "BranchName", branchName },
            { "CustomerName", customerName },
            { "TotalSalesAmount", totalSalesAmount.ToString("N2") },
            { "TotalDiscountAmount", totalDiscountAmount.ToString("N2") },
            { "TotalSalesOrders", totalSalesOrders.ToString() },
            { "TotalItemsSales", totalItemsSales.ToString() },
            { "GeneratedDate", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") },
            { "ReportTitle", $"{customerName} Wise Product Sales Report ({request.FromDate:dd/MM/yyyy} - {request.ToDate:dd/MM/yyyy})" }
        };
    }
}