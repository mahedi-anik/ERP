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

public class GetSupplierDateWiseProductSalesReportHandler(
    ILogger<GetSupplierDateWiseProductSalesReportHandler> logger,
    GetSupplierDateWiseProductSalesReportValidator validator,
    IAuthenticationContextProvider authenticationContext,
    IReportService reportService,
    IBaseRepository<SalesOrder> salesOrderRepository,
    IBaseRepository<SalesOrderDetail> salesOrderDetailRepository,
    IBaseRepository<Product> productRepository,
    IBaseRepository<Supplier> supplierRepository,
    IBaseRepository<Branch> branchRepository,
    IBaseRepository<Warehouse> warehouseRepository
) : IRequestHandler<GetSupplierDateWiseProductSalesReportQuery, QueryRecordResponse<FileResponse>>
{
    private readonly ILogger<GetSupplierDateWiseProductSalesReportHandler> _logger = logger;
    private readonly GetSupplierDateWiseProductSalesReportValidator _validator = validator;
    private readonly IReportService _reportService = reportService;
    private readonly IAuthenticationContextProvider _authenticationContextProvider = authenticationContext;

    private readonly IBaseRepository<SalesOrder> _salesOrderRepository = salesOrderRepository;
    private readonly IBaseRepository<SalesOrderDetail> _salesOrderDetailRepository = salesOrderDetailRepository;
    private readonly IBaseRepository<Product> _productRepository = productRepository;
    private readonly IBaseRepository<Supplier> _supplierRepository = supplierRepository;
    private readonly IBaseRepository<Branch> _branchRepository = branchRepository;
    private readonly IBaseRepository<Warehouse> _warehouseRepository = warehouseRepository;

    public async Task<QueryRecordResponse<FileResponse>> Handle(
        GetSupplierDateWiseProductSalesReportQuery request,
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
                    ReportName: ReportConstant.SupplierDateWiseProductSalesReport,
                    ReportType: request.ReportType,
                    lang: null,
                    ReportParameters: await GetReportParameters(request, cancellationToken),
                    DataSources: dataSources
                ));

            var fileResponse = new FileResponse
            {
                ReportName = ReportNameBuilderUtility.GetReportName(
                    $"SupplierDateWiseProductSalesReport_{request.FromDate:yyyyMMdd}_{request.ToDate:yyyyMMdd}",
                    request.ReportType),
                ReportType = request.ReportType.ToString(),
                Bytes = reportFileByte
            };

            return QueryRecordResponse<FileResponse>.BuildSuccessResponse(
                fileResponse, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating Supplier Date Wise Product Sales Report");
            return QueryRecordResponse<FileResponse>.BuildErrorResponse(
                ex.Message, _authenticationContextProvider.GetAuthenticationContext().RequestUri);
        }
    }

    private async Task<Dictionary<string, DataTable>> PrepareDataSources(
        GetSupplierDateWiseProductSalesReportQuery request,
        CancellationToken cancellationToken)
    {
        var fromDateTime = request.FromDate.ToDateTime(TimeOnly.MinValue);
        var toDateTime = request.ToDate.ToDateTime(TimeOnly.MaxValue);

        // Main query with all necessary Includes (Eager Loading)
        var query = _salesOrderRepository.GetAsQueryable(
            filter: po => po.OrderDate >= fromDateTime && po.OrderDate <= toDateTime);

        if (!string.IsNullOrEmpty(request.BranchId))
            query = query.Where(po => po.BranchId == request.BranchId);

        if (!string.IsNullOrEmpty(request.SupplierId))
        {
            query = query.Where(po => po.SalesOrderDetails
                .Any(detail => detail.SupplierId == request.SupplierId));
        }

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
                // Apply supplier filter at detail level (if provided)
                if (!string.IsNullOrEmpty(request.SupplierId) && detail.SupplierId != request.SupplierId)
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
        GetSupplierDateWiseProductSalesReportQuery request,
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

        if (!string.IsNullOrEmpty(request.SupplierId))
        {
            // Supplier-wise aggregation at database level
            var supplierAggregates = await baseQuery
                .SelectMany(po => po.SalesOrderDetails
                    .Where(d => d.SupplierId == request.SupplierId)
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

            if (supplierAggregates != null)
            {
                totalSalesAmount = supplierAggregates.TotalSalesAmount;
                totalDiscountAmount = supplierAggregates.TotalDiscountAmount;
                totalSalesOrders = supplierAggregates.TotalSalesOrders;
                totalItemsSales = supplierAggregates.TotalItemsSales;
            }
        }
        else
        {
            // All suppliers aggregation at database level
            var allSuppliersAggregates = await baseQuery
                .GroupBy(x => 1)
                .Select(g => new
                {
                    TotalSalesAmount = g.Sum(po => po.TotalAmount),
                    TotalDiscountAmount = g.Sum(po => po.TotalDiscount),
                    TotalSalesOrders = g.Count(),
                    TotalItemsSales = g.Sum(po => po.SalesOrderDetails.Sum(d => d.Quantity))
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (allSuppliersAggregates != null)
            {
                totalSalesAmount = allSuppliersAggregates.TotalSalesAmount;
                totalDiscountAmount = allSuppliersAggregates.TotalDiscountAmount;
                totalSalesOrders = allSuppliersAggregates.TotalSalesOrders;
                totalItemsSales = allSuppliersAggregates.TotalItemsSales;
            }
        }

        // Branch Name
        string branchName = "All Branches";
        if (!string.IsNullOrEmpty(request.BranchId))
        {
            var branch = await _branchRepository.FindAsync(request.BranchId);
            branchName = branch?.BranchName ?? request.BranchId;
        }

        // Supplier Name
        string supplierName = "All Suppliers";
        if (!string.IsNullOrEmpty(request.SupplierId))
        {
            var supplier = await _supplierRepository.FindAsync(request.SupplierId);
            supplierName = supplier?.SupplierName ?? request.SupplierId;
        }

        return new Dictionary<string, string>
        {
            { "FromDate", request.FromDate.ToString("dd/MM/yyyy") },
            { "ToDate", request.ToDate.ToString("dd/MM/yyyy") },
            { "BranchName", branchName },
            { "SupplierName", supplierName },
            { "TotalSalesAmount", totalSalesAmount.ToString("N2") },
            { "TotalDiscountAmount", totalDiscountAmount.ToString("N2") },
            { "TotalSalesOrders", totalSalesOrders.ToString() },
            { "TotalItemsSales", totalItemsSales.ToString() },
            { "GeneratedDate", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") },
            { "ReportTitle", $"{supplierName} Wise Product Sales Report ({request.FromDate:dd/MM/yyyy} - {request.ToDate:dd/MM/yyyy})" }
        };
    }
}