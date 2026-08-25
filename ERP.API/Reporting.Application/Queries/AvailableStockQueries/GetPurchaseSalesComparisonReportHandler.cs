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
using static Reporting.Domain.Enums.Enums;

namespace Reporting.Application.Queries.AvailableStockQueries;

public class GetPurchaseSalesComparisonReportHandler(
    ILogger<GetPurchaseSalesComparisonReportHandler> logger,
    GetPurchaseSalesComparisonReportValidator validator,
    IAuthenticationContextProvider authenticationContext,
    IReportService reportService,
    IBaseRepository<PurchaseOrder> purchaseOrderRepository,
    IBaseRepository<PurchaseOrderDetail> purchaseOrderDetailRepository,
    IBaseRepository<SalesOrder> salesOrderRepository,
    IBaseRepository<SalesOrderDetail> salesOrderDetailRepository,
    IBaseRepository<Product> productRepository,
    IBaseRepository<Branch> branchRepository,
    IBaseRepository<Warehouse> warehouseRepository
) : IRequestHandler<GetPurchaseSalesComparisonReportQuery, QueryRecordResponse<FileResponse>>
{
    private readonly ILogger<GetPurchaseSalesComparisonReportHandler> _logger = logger;
    private readonly GetPurchaseSalesComparisonReportValidator _validator = validator;
    private readonly IReportService _reportService = reportService;
    private readonly IAuthenticationContextProvider _authenticationContextProvider = authenticationContext;

    private readonly IBaseRepository<PurchaseOrder> _purchaseOrderRepository = purchaseOrderRepository;
    private readonly IBaseRepository<PurchaseOrderDetail> _purchaseOrderDetailRepository = purchaseOrderDetailRepository;
    private readonly IBaseRepository<SalesOrder> _salesOrderRepository = salesOrderRepository;
    private readonly IBaseRepository<SalesOrderDetail> _salesOrderDetailRepository = salesOrderDetailRepository;
    private readonly IBaseRepository<Product> _productRepository = productRepository;
    private readonly IBaseRepository<Branch> _branchRepository = branchRepository;
    private readonly IBaseRepository<Warehouse> _warehouseRepository = warehouseRepository;

    public async Task<QueryRecordResponse<FileResponse>> Handle(
        GetPurchaseSalesComparisonReportQuery request,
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
                    ReportName: ReportConstant.PurchaseSalesComparisonReport,
                    ReportType: request.ReportType,
                    lang: null,
                    ReportParameters: await GetReportParameters(request, cancellationToken),
                    DataSources: dataSources
                ));

            var fileResponse = new FileResponse
            {
                ReportName = ReportNameBuilderUtility.GetReportName(
                    $"PurchaseSalesComparisonReport_{request.FromDate:yyyyMMdd}_{request.ToDate:yyyyMMdd}",
                    request.ReportType),
                ReportType = request.ReportType.ToString(),
                Bytes = reportFileByte
            };

            return QueryRecordResponse<FileResponse>.BuildSuccessResponse(
                fileResponse, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating Purchase vs Sales Comparison Report");
            return QueryRecordResponse<FileResponse>.BuildErrorResponse(
                ex.Message, _authenticationContextProvider.GetAuthenticationContext().RequestUri);
        }
    }

    private async Task<Dictionary<string, DataTable>> PrepareDataSources(
        GetPurchaseSalesComparisonReportQuery request,
        CancellationToken cancellationToken)
    {
        var fromDateTime = request.FromDate.ToDateTime(TimeOnly.MinValue);
        var toDateTime = request.ToDate.ToDateTime(TimeOnly.MaxValue);

        // Get purchase data
        var purchaseQuery = _purchaseOrderDetailRepository.GetAsQueryable()
            .Where(d => d.PurchaseOrder.OrderDate >= fromDateTime &&
                       d.PurchaseOrder.OrderDate <= toDateTime &&
                       d.PurchaseOrder.BranchId == request.BranchId);

        if (!string.IsNullOrEmpty(request.WarehouseId))
        {
            purchaseQuery = purchaseQuery.Where(d => d.PurchaseOrder.WarehouseId == request.WarehouseId);
        }
        if (!string.IsNullOrEmpty(request.ProductId))
        {
            purchaseQuery = purchaseQuery.Where(d => d.ProductId == request.ProductId);
        }

        // Get sales data
        var salesQuery = _salesOrderDetailRepository.GetAsQueryable()
            .Where(d => d.SalesOrder.OrderDate >= fromDateTime &&
                       d.SalesOrder.OrderDate <= toDateTime &&
                       d.SalesOrder.BranchId == request.BranchId);

        if (!string.IsNullOrEmpty(request.WarehouseId))
        {
            salesQuery = salesQuery.Where(d => d.WareHouseId == request.WarehouseId);
        }
        if (!string.IsNullOrEmpty(request.ProductId))
        {
            salesQuery = salesQuery.Where(d => d.ProductId == request.ProductId);
        }

        // Group by period
        var comparisons = new List<PurchaseSalesComparisonResponse>();

        if (request.Period == ComparisonPeriod.Daily)
        {
            // Daily comparison
            var purchaseDaily = await purchaseQuery
                .GroupBy(d => d.PurchaseOrder.OrderDate.Date)
                .Select(g => new { Period = g.Key, PurchaseQuantity = g.Sum(d => d.Quantity), PurchaseValue = g.Sum(d => d.TotalPrice ?? 0) })
                .ToListAsync(cancellationToken);

            var salesDaily = await salesQuery
                .GroupBy(d => d.SalesOrder.OrderDate.Date)
                .Select(g => new { Period = g.Key, SalesQuantity = g.Sum(d => d.Quantity), SalesValue = g.Sum(d => d.TotalPrice) })
                .ToListAsync(cancellationToken);

            var allDates = purchaseDaily.Select(x => x.Period)
                .Union(salesDaily.Select(x => x.Period))
                .OrderBy(x => x)
                .ToList();

            foreach (var date in allDates)
            {
                var purchase = purchaseDaily.FirstOrDefault(p => p.Period == date);
                var sale = salesDaily.FirstOrDefault(s => s.Period == date);

                comparisons.Add(new PurchaseSalesComparisonResponse
                {
                    Period = date.ToString("dd/MM/yyyy"),
                    PurchaseQuantity = purchase?.PurchaseQuantity ?? 0,
                    PurchaseValue = purchase?.PurchaseValue ?? 0,
                    SalesQuantity = sale?.SalesQuantity ?? 0,
                    SalesValue = sale?.SalesValue ?? 0,
                    VarianceQuantity = (sale?.SalesQuantity ?? 0) - (purchase?.PurchaseQuantity ?? 0),
                    VarianceValue = (sale?.SalesValue ?? 0) - (purchase?.PurchaseValue ?? 0)
                });
            }
        }
        else if (request.Period == ComparisonPeriod.Monthly)
        {
            // Monthly comparison
            var purchaseMonthly = await purchaseQuery
                .GroupBy(d => new { d.PurchaseOrder.OrderDate.Year, d.PurchaseOrder.OrderDate.Month })
                .Select(g => new { Period = g.Key, PurchaseQuantity = g.Sum(d => d.Quantity), PurchaseValue = g.Sum(d => d.TotalPrice ?? 0) })
                .ToListAsync(cancellationToken);

            var salesMonthly = await salesQuery
                .GroupBy(d => new { d.SalesOrder.OrderDate.Year, d.SalesOrder.OrderDate.Month })
                .Select(g => new { Period = g.Key, SalesQuantity = g.Sum(d => d.Quantity), SalesValue = g.Sum(d => d.TotalPrice) })
                .ToListAsync(cancellationToken);

            var allPeriods = purchaseMonthly.Select(x => x.Period)
                .Union(salesMonthly.Select(x => x.Period))
                .OrderBy(x => x.Year).ThenBy(x => x.Month)
                .ToList();

            foreach (var period in allPeriods)
            {
                var purchase = purchaseMonthly.FirstOrDefault(p => p.Period.Year == period.Year && p.Period.Month == period.Month);
                var sale = salesMonthly.FirstOrDefault(s => s.Period.Year == period.Year && s.Period.Month == period.Month);

                comparisons.Add(new PurchaseSalesComparisonResponse
                {
                    Period = $"{period.Month:00}/{period.Year}",
                    PurchaseQuantity = purchase?.PurchaseQuantity ?? 0,
                    PurchaseValue = purchase?.PurchaseValue ?? 0,
                    SalesQuantity = sale?.SalesQuantity ?? 0,
                    SalesValue = sale?.SalesValue ?? 0,
                    VarianceQuantity = (sale?.SalesQuantity ?? 0) - (purchase?.PurchaseQuantity ?? 0),
                    VarianceValue = (sale?.SalesValue ?? 0) - (purchase?.PurchaseValue ?? 0)
                });
            }
        }
        else if (request.Period == ComparisonPeriod.Quarterly)
        {
            // Quarterly comparison
            var purchaseQuarterly = await purchaseQuery
                .GroupBy(d => new { d.PurchaseOrder.OrderDate.Year, Quarter = (d.PurchaseOrder.OrderDate.Month - 1) / 3 + 1 })
                .Select(g => new { Period = g.Key, PurchaseQuantity = g.Sum(d => d.Quantity), PurchaseValue = g.Sum(d => d.TotalPrice ?? 0) })
                .ToListAsync(cancellationToken);

            var salesQuarterly = await salesQuery
                .GroupBy(d => new { d.SalesOrder.OrderDate.Year, Quarter = (d.SalesOrder.OrderDate.Month - 1) / 3 + 1 })
                .Select(g => new { Period = g.Key, SalesQuantity = g.Sum(d => d.Quantity), SalesValue = g.Sum(d => d.TotalPrice) })
                .ToListAsync(cancellationToken);

            var allPeriods = purchaseQuarterly.Select(x => x.Period)
                .Union(salesQuarterly.Select(x => x.Period))
                .OrderBy(x => x.Year).ThenBy(x => x.Quarter)
                .ToList();

            foreach (var period in allPeriods)
            {
                var purchase = purchaseQuarterly.FirstOrDefault(p => p.Period.Year == period.Year && p.Period.Quarter == period.Quarter);
                var sale = salesQuarterly.FirstOrDefault(s => s.Period.Year == period.Year && s.Period.Quarter == period.Quarter);

                comparisons.Add(new PurchaseSalesComparisonResponse
                {
                    Period = $"Q{period.Quarter} {period.Year}",
                    PurchaseQuantity = purchase?.PurchaseQuantity ?? 0,
                    PurchaseValue = purchase?.PurchaseValue ?? 0,
                    SalesQuantity = sale?.SalesQuantity ?? 0,
                    SalesValue = sale?.SalesValue ?? 0,
                    VarianceQuantity = (sale?.SalesQuantity ?? 0) - (purchase?.PurchaseQuantity ?? 0),
                    VarianceValue = (sale?.SalesValue ?? 0) - (purchase?.PurchaseValue ?? 0)
                });
            }
        }
        else if (request.Period == ComparisonPeriod.Yearly)
        {
            // Yearly comparison
            var purchaseYearly = await purchaseQuery
                .GroupBy(d => d.PurchaseOrder.OrderDate.Year)
                .Select(g => new { Period = g.Key, PurchaseQuantity = g.Sum(d => d.Quantity), PurchaseValue = g.Sum(d => d.TotalPrice ?? 0) })
                .ToListAsync(cancellationToken);

            var salesYearly = await salesQuery
                .GroupBy(d => d.SalesOrder.OrderDate.Year)
                .Select(g => new { Period = g.Key, SalesQuantity = g.Sum(d => d.Quantity), SalesValue = g.Sum(d => d.TotalPrice) })
                .ToListAsync(cancellationToken);

            var allYears = purchaseYearly.Select(x => x.Period)
                .Union(salesYearly.Select(x => x.Period))
                .OrderBy(x => x)
                .ToList();

            foreach (var year in allYears)
            {
                var purchase = purchaseYearly.FirstOrDefault(p => p.Period == year);
                var sale = salesYearly.FirstOrDefault(s => s.Period == year);

                comparisons.Add(new PurchaseSalesComparisonResponse
                {
                    Period = year.ToString(),
                    PurchaseQuantity = purchase?.PurchaseQuantity ?? 0,
                    PurchaseValue = purchase?.PurchaseValue ?? 0,
                    SalesQuantity = sale?.SalesQuantity ?? 0,
                    SalesValue = sale?.SalesValue ?? 0,
                    VarianceQuantity = (sale?.SalesQuantity ?? 0) - (purchase?.PurchaseQuantity ?? 0),
                    VarianceValue = (sale?.SalesValue ?? 0) - (purchase?.PurchaseValue ?? 0)
                });
            }
        }

        var dataTable = comparisons.Any()
            ? DataTableUtility.ToDataTable(comparisons)
            : new DataTable("StockDetails");

        return new Dictionary<string, DataTable>
        {
            { "StockDetails", dataTable }
        };
    }

    private async Task<Dictionary<string, string>> GetReportParameters(
        GetPurchaseSalesComparisonReportQuery request,
        CancellationToken cancellationToken)
    {
        var branch = await _branchRepository.FindAsync(request.BranchId);
        string branchName = branch?.BranchName ?? request.BranchId;

        string warehouseName = "All Warehouses";
        if (!string.IsNullOrEmpty(request.WarehouseId))
        {
            var warehouse = await _warehouseRepository.FindAsync(request.WarehouseId);
            warehouseName = warehouse?.WarehouseName ?? request.WarehouseId;
        }

        string productName = "All Products";
        if (!string.IsNullOrEmpty(request.ProductId))
        {
            var product = await _productRepository.FindAsync(request.ProductId);
            productName = product?.ProductName ?? request.ProductId;
        }

        var fromDateTime = request.FromDate.ToDateTime(TimeOnly.MinValue);
        var toDateTime = request.ToDate.ToDateTime(TimeOnly.MaxValue);

        // Calculate totals
        var totalPurchaseQuantity = await _purchaseOrderDetailRepository.GetAsQueryable()
            .Where(d => d.PurchaseOrder.OrderDate >= fromDateTime &&
                       d.PurchaseOrder.OrderDate <= toDateTime &&
                       d.PurchaseOrder.BranchId == request.BranchId)
            .SumAsync(d => d.Quantity, cancellationToken);

        var totalPurchaseValue = await _purchaseOrderDetailRepository.GetAsQueryable()
            .Where(d => d.PurchaseOrder.OrderDate >= fromDateTime &&
                       d.PurchaseOrder.OrderDate <= toDateTime &&
                       d.PurchaseOrder.BranchId == request.BranchId)
            .SumAsync(d => d.TotalPrice ?? 0, cancellationToken);

        var totalSalesQuantity = await _salesOrderDetailRepository.GetAsQueryable()
            .Where(d => d.SalesOrder.OrderDate >= fromDateTime &&
                       d.SalesOrder.OrderDate <= toDateTime &&
                       d.SalesOrder.BranchId == request.BranchId)
            .SumAsync(d => d.Quantity, cancellationToken);

        var totalSalesValue = await _salesOrderDetailRepository.GetAsQueryable()
            .Where(d => d.SalesOrder.OrderDate >= fromDateTime &&
                       d.SalesOrder.OrderDate <= toDateTime &&
                       d.SalesOrder.BranchId == request.BranchId)
            .SumAsync(d => d.TotalPrice, cancellationToken);

        var periodName = request.Period.ToString();
        var varianceQuantity = totalSalesQuantity - totalPurchaseQuantity;
        var varianceValue = totalSalesValue - totalPurchaseValue;

        return new Dictionary<string, string>
        {
            { "BranchName", branchName },
            { "WarehouseName", warehouseName },
            { "ProductName", productName },
            { "FromDate", request.FromDate.ToString("dd/MM/yyyy") },
            { "ToDate", request.ToDate.ToString("dd/MM/yyyy") },
            { "Period", periodName },
            { "TotalPurchaseQuantity", totalPurchaseQuantity.ToString() },
            { "TotalPurchaseValue", totalPurchaseValue.ToString("N2") },
            { "TotalSalesQuantity", totalSalesQuantity.ToString() },
            { "TotalSalesValue", totalSalesValue.ToString("N2") },
            { "VarianceQuantity", varianceQuantity.ToString() },
            { "VarianceValue", varianceValue.ToString("N2") },
            { "GeneratedDate", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") },
            { "ReportTitle", $"Purchase vs Sales Comparison Report - {branchName} ({periodName})" }
        };
    }
}

