using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Application.Utilities;
using Base.Domain.Entities.Company;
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

public class GetProductDateWiseSalesReportHandler(
    ILogger<GetProductDateWiseSalesReportHandler> logger,
    GetProductDateWiseSalesReportValidator validator,
    IAuthenticationContextProvider authenticationContext,
    IReportService reportService,
    IBaseRepository<SalesOrder> salesOrderRepository,
    IBaseRepository<SalesOrderDetail> salesOrderDetailRepository,
    IBaseRepository<Product> productRepository,
    IBaseRepository<Supplier> supplierRepository,
    IBaseRepository<Branch> branchRepository,
    IBaseRepository<Warehouse> warehouseRepository
) : IRequestHandler<GetProductDateWiseSalesReportQuery, QueryRecordResponse<FileResponse>>
{
    private readonly ILogger<GetProductDateWiseSalesReportHandler> _logger = logger;
    private readonly GetProductDateWiseSalesReportValidator _validator = validator;
    private readonly IReportService _reportService = reportService;
    private readonly IAuthenticationContextProvider _authenticationContextProvider = authenticationContext;

    private readonly IBaseRepository<SalesOrder> _salesOrderRepository = salesOrderRepository;
    private readonly IBaseRepository<SalesOrderDetail> _salesOrderDetailRepository = salesOrderDetailRepository;
    private readonly IBaseRepository<Product> _productRepository = productRepository;
    private readonly IBaseRepository<Supplier> _supplierRepository = supplierRepository;
    private readonly IBaseRepository<Branch> _branchRepository = branchRepository;
    private readonly IBaseRepository<Warehouse> _warehouseRepository = warehouseRepository;

    public async Task<QueryRecordResponse<FileResponse>> Handle(
        GetProductDateWiseSalesReportQuery request,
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
                    ReportName: ReportConstant.ProductDateWiseSalesReport,
                    ReportType: request.ReportType,
                    lang: null,
                    ReportParameters: await GetReportParameters(request, cancellationToken),
                    DataSources: dataSources
                ));

            var fileResponse = new FileResponse
            {
                ReportName = ReportNameBuilderUtility.GetReportName(
                    $"ProductDateWiseSalesReport_{request.FromDate:yyyyMMdd}_{request.ToDate:yyyyMMdd}",
                    request.ReportType),
                ReportType = request.ReportType.ToString(),
                Bytes = reportFileByte
            };

            return QueryRecordResponse<FileResponse>.BuildSuccessResponse(
                fileResponse, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating Product Date Wise Sales Report");
            return QueryRecordResponse<FileResponse>.BuildErrorResponse(
                ex.Message, _authenticationContextProvider.GetAuthenticationContext().RequestUri);
        }
    }

    private async Task<Dictionary<string, DataTable>> PrepareDataSources(
        GetProductDateWiseSalesReportQuery request,
        CancellationToken cancellationToken)
    {
        var fromDateTime = request.FromDate.ToDateTime(TimeOnly.MinValue);
        var toDateTime = request.ToDate.ToDateTime(TimeOnly.MaxValue);

        // Build efficient query with Includes (Join in one go)
        var query = _salesOrderRepository.GetAsQueryable(
            filter: po => po.OrderDate >= fromDateTime && po.OrderDate <= toDateTime);

        if (!string.IsNullOrEmpty(request.BranchId))
        {
            query = query.Where(po => po.BranchId == request.BranchId);
        }

        if (!string.IsNullOrEmpty(request.ProductId))
        {
            query = query.Where(po => po.SalesOrderDetails
                .Any(detail => detail.ProductId == request.ProductId));
        }

        // Eager loading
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

        // Now build response list
        var salesDetails = new List<SalesOrderDetailResponse>();

        foreach (var order in salesOrders)
        {
            foreach (var detail in order.SalesOrderDetails ?? Enumerable.Empty<SalesOrderDetail>())
            {
                // Apply product filter at detail level (if provided)
                if (!string.IsNullOrEmpty(request.ProductId) && detail.ProductId != request.ProductId)
                    continue;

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
        GetProductDateWiseSalesReportQuery request,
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

        if (!string.IsNullOrEmpty(request.ProductId))
        {
            // Product-wise aggregation at database level
            var productAggregates = await baseQuery
                .SelectMany(po => po.SalesOrderDetails
                    .Where(d => d.ProductId == request.ProductId)
                    .Select(d => new
                    {
                        po.Id,
                        po.TotalDiscount,
                        d.Quantity,
                        d.TotalPrice
                    }))
                .GroupBy(x => 1)
                .Select(g => new
                {
                    TotalSalesAmount = g.Sum(x => x.TotalPrice),
                    TotalDiscountAmount = g.Sum(x => x.TotalDiscount),
                    TotalSalesOrders = g.Select(x => x.Id).Distinct().Count(),
                    TotalItemsSales = g.Sum(x => x.Quantity)
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (productAggregates != null)
            {
                totalSalesAmount = productAggregates.TotalSalesAmount;
                totalDiscountAmount = productAggregates.TotalDiscountAmount;
                totalSalesOrders = productAggregates.TotalSalesOrders;
                totalItemsSales = productAggregates.TotalItemsSales;
            }
        }
        else
        {
            // All products aggregation at database level
            var allProductsAggregates = await baseQuery
                .GroupBy(x => 1)
                .Select(g => new
                {
                    TotalSalesAmount = g.Sum(po => po.TotalAmount),
                    TotalDiscountAmount = g.Sum(po => po.TotalDiscount),
                    TotalSalesOrders = g.Count(),
                    TotalItemsSales = g.Sum(po => po.SalesOrderDetails.Sum(d => d.Quantity))
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (allProductsAggregates != null)
            {
                totalSalesAmount = allProductsAggregates.TotalSalesAmount;
                totalDiscountAmount = allProductsAggregates.TotalDiscountAmount;
                totalSalesOrders = allProductsAggregates.TotalSalesOrders;
                totalItemsSales = allProductsAggregates.TotalItemsSales;
            }
        }

        // Branch Name
        string branchName = "All Branches";
        if (!string.IsNullOrEmpty(request.BranchId))
        {
            var branch = await _branchRepository.FindAsync(request.BranchId);
            branchName = branch?.BranchName ?? request.BranchId;
        }

        // Product Name
        string productName = "All Products";
        if (!string.IsNullOrEmpty(request.ProductId))
        {
            var product = await _productRepository.FindAsync(request.ProductId);
            productName = product?.ProductName ?? request.ProductId;
        }

        return new Dictionary<string, string>
        {
            { "FromDate", request.FromDate.ToString("dd/MM/yyyy") },
            { "ToDate", request.ToDate.ToString("dd/MM/yyyy") },
            { "BranchName", branchName },
            { "ProductName", productName },
            { "TotalSalesAmount", totalSalesAmount.ToString("N2") },
            { "TotalDiscountAmount", totalDiscountAmount.ToString("N2") },
            { "TotalSalesOrders", totalSalesOrders.ToString() },
            { "TotalItemsSales", totalItemsSales.ToString() },
            { "GeneratedDate", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") },
            { "ReportTitle", !string.IsNullOrEmpty(request.ProductId)
                ? $"{productName} Wise Sales Report ({request.FromDate:dd/MM/yyyy} - {request.ToDate:dd/MM/yyyy})"
                : $"Product Wise Sales Report ({request.FromDate:dd/MM/yyyy} - {request.ToDate:dd/MM/yyyy})" }
        };
    }
}