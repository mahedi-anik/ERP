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

public class GetDateWiseProductSalesReportHandler(
    ILogger<GetDateWiseProductSalesReportHandler> logger,
    GetDateWiseProductSalesReportValidator validator,
    IAuthenticationContextProvider authenticationContext,
    IReportService reportService,
    IBaseRepository<SalesOrder> salesOrderRepository,
    IBaseRepository<SalesOrderDetail> salesOrderDetailRepository,
    IBaseRepository<Product> productRepository,
    IBaseRepository<Supplier> supplierRepository,
    IBaseRepository<Branch> branchRepository,
    IBaseRepository<Warehouse> warehouseRepository
) : IRequestHandler<GetDateWiseProductSalesReportQuery, QueryRecordResponse<FileResponse>>
{
    private readonly ILogger<GetDateWiseProductSalesReportHandler> _logger = logger;
    private readonly GetDateWiseProductSalesReportValidator _validator = validator;
    private readonly IReportService _reportService = reportService;
    private readonly IAuthenticationContextProvider _authenticationContextProvider = authenticationContext;

    private readonly IBaseRepository<SalesOrder> _salesOrderRepository = salesOrderRepository;
    private readonly IBaseRepository<SalesOrderDetail> _salesOrderDetailRepository = salesOrderDetailRepository;
    private readonly IBaseRepository<Product> _productRepository = productRepository;
    private readonly IBaseRepository<Supplier> _supplierRepository = supplierRepository;
    private readonly IBaseRepository<Branch> _branchRepository = branchRepository;
    private readonly IBaseRepository<Warehouse> _warehouseRepository = warehouseRepository;

    public async Task<QueryRecordResponse<FileResponse>> Handle(
        GetDateWiseProductSalesReportQuery request,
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
                    ReportName: ReportConstant.DateWiseProductSalesReport,
                    ReportType: request.ReportType,
                    lang: null,
                    ReportParameters: await GetReportParameters(request, cancellationToken),
                    DataSources: dataSources
                ));

            var fileResponse = new FileResponse
            {
                ReportName = ReportNameBuilderUtility.GetReportName(
                    $"DateWiseProduct-SalesReport_{request.FromDate:yyyyMMdd}_{request.ToDate:yyyyMMdd}",
                    request.ReportType),
                ReportType = request.ReportType.ToString(),
                Bytes = reportFileByte
            };

            return QueryRecordResponse<FileResponse>.BuildSuccessResponse(
                fileResponse, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating Date Wise Product Sales Report");
            return QueryRecordResponse<FileResponse>.BuildErrorResponse(
                ex.Message, _authenticationContextProvider.GetAuthenticationContext().RequestUri);
        }
    }

    private async Task<Dictionary<string, DataTable>> PrepareDataSources(
        GetDateWiseProductSalesReportQuery request,
        CancellationToken cancellationToken)
    {
        var fromDateTime = request.FromDate.ToDateTime(TimeOnly.MinValue);
        var toDateTime = request.ToDate.ToDateTime(TimeOnly.MaxValue);

        // Build efficient query with eager loading
        var query = _salesOrderRepository.GetAsQueryable(
            filter: po => po.OrderDate >= fromDateTime && po.OrderDate <= toDateTime);

        if (!string.IsNullOrEmpty(request.BranchId))
        {
            query = query.Where(po => po.BranchId == request.BranchId);
        }

        // Eager load all related entities in one query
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
        GetDateWiseProductSalesReportQuery request,
        CancellationToken cancellationToken)
    {
        var fromDateTime = request.FromDate.ToDateTime(TimeOnly.MinValue);
        var toDateTime = request.ToDate.ToDateTime(TimeOnly.MaxValue);

        var query = _salesOrderRepository.GetAsQueryable(
            filter: po => po.OrderDate >= fromDateTime && po.OrderDate <= toDateTime);

        if (!string.IsNullOrEmpty(request.BranchId))
            query = query.Where(po => po.BranchId == request.BranchId);

        var filteredOrders = await query
            .Include(po => po.SalesOrderDetails)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var totalSalesAmount = filteredOrders.Sum(po => po.TotalAmount);
        var totalDiscountAmount = filteredOrders.Sum(po => po.TotalDiscount);
        var totalSalesOrders = filteredOrders.Count;

        var totalItemsSales = filteredOrders
            .SelectMany(po => po.SalesOrderDetails ?? Enumerable.Empty<SalesOrderDetail>())
            .Sum(d => d.Quantity);

        // Branch Name
        string branchName = "All Branches";
        if (!string.IsNullOrEmpty(request.BranchId))
        {
            var branch = await _branchRepository.FindAsync(request.BranchId);
            branchName = branch?.BranchName ?? request.BranchId;
        }

        return new Dictionary<string, string>
        {
            { "FromDate", request.FromDate.ToString("dd/MM/yyyy") },
            { "ToDate", request.ToDate.ToString("dd/MM/yyyy") },
            { "BranchName", branchName },
            { "TotalSalesAmount", totalSalesAmount.ToString("N2") },
            { "TotalDiscountAmount", totalDiscountAmount.ToString("N2") },
            { "TotalSalesOrders", totalSalesOrders.ToString() },
            { "TotalItemsSales", totalItemsSales.ToString() },
            { "GeneratedDate", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") },
            { "ReportTitle", $"Date Wise Product Sales Report ({request.FromDate:dd/MM/yyyy} - {request.ToDate:dd/MM/yyyy})" }
        };
    }
}