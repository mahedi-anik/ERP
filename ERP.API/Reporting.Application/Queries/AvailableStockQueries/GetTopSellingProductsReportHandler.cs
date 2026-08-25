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

namespace Reporting.Application.Queries.AvailableStockQueries;

public class GetTopSellingProductsReportHandler(
    ILogger<GetTopSellingProductsReportHandler> logger,
    GetTopSellingProductsReportValidator validator,
    IAuthenticationContextProvider authenticationContext,
    IReportService reportService,
    IBaseRepository<SalesOrderDetail> salesOrderDetailRepository,
    IBaseRepository<Product> productRepository,
    IBaseRepository<Branch> branchRepository,
    IBaseRepository<Warehouse> warehouseRepository
) : IRequestHandler<GetTopSellingProductsReportQuery, QueryRecordResponse<FileResponse>>
{
    private readonly ILogger<GetTopSellingProductsReportHandler> _logger = logger;
    private readonly GetTopSellingProductsReportValidator _validator = validator;
    private readonly IReportService _reportService = reportService;
    private readonly IAuthenticationContextProvider _authenticationContextProvider = authenticationContext;

    private readonly IBaseRepository<SalesOrderDetail> _salesOrderDetailRepository = salesOrderDetailRepository;
    private readonly IBaseRepository<Product> _productRepository = productRepository;
    private readonly IBaseRepository<Branch> _branchRepository = branchRepository;
    private readonly IBaseRepository<Warehouse> _warehouseRepository = warehouseRepository;

    public async Task<QueryRecordResponse<FileResponse>> Handle(
        GetTopSellingProductsReportQuery request,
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
                    ReportName: ReportConstant.TopSellingProductsReport,
                    ReportType: request.ReportType,
                    lang: null,
                    ReportParameters: await GetReportParameters(request, cancellationToken),
                    DataSources: dataSources
                ));

            var fileResponse = new FileResponse
            {
                ReportName = ReportNameBuilderUtility.GetReportName(
                    $"TopSellingProductsReport_{request.FromDate:yyyyMMdd}_{request.ToDate:yyyyMMdd}",
                    request.ReportType),
                ReportType = request.ReportType.ToString(),
                Bytes = reportFileByte
            };

            return QueryRecordResponse<FileResponse>.BuildSuccessResponse(
                fileResponse, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating Stock Movement Report");
            return QueryRecordResponse<FileResponse>.BuildErrorResponse(
                ex.Message, _authenticationContextProvider.GetAuthenticationContext().RequestUri);
        }
    }
    private async Task<Dictionary<string, DataTable>> PrepareDataSources(
    GetTopSellingProductsReportQuery request,
    CancellationToken cancellationToken)
    {
        var fromDateTime = request.FromDate.ToDateTime(TimeOnly.MinValue);
        var toDateTime = request.ToDate.ToDateTime(TimeOnly.MaxValue);

        // Build sales query
        var salesQuery = _salesOrderDetailRepository.GetAsQueryable()
            .Where(d => d.SalesOrder.OrderDate >= fromDateTime &&
                       d.SalesOrder.OrderDate <= toDateTime &&
                       d.SalesOrder.BranchId == request.BranchId);

        if (!string.IsNullOrEmpty(request.WarehouseId))
        {
            salesQuery = salesQuery.Where(d => d.WareHouseId == request.WarehouseId);
        }

        // Group by product and calculate metrics
        var topProducts = await salesQuery
            .GroupBy(d => d.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                TotalQuantitySold = g.Sum(d => d.Quantity),
                TotalSalesValue = g.Sum(d => d.TotalPrice),
                AverageUnitPrice = g.Average(d => d.UnitPrice),
                OrderCount = g.Select(d => d.SalesOrderId).Distinct().Count()
            })
            .OrderByDescending(x => x.TotalQuantitySold)
            .Take(request.TopCount)
            .ToListAsync(cancellationToken);

        var topSellingProducts = new List<TopSellingProductResponse>();
        int rank = 1;

        foreach (var product in topProducts)
        {
            var productDetails = await _productRepository.FindAsync(product.ProductId);
            if (productDetails == null) continue;

            // Calculate contribution percentage
            var totalSalesAllProducts = await salesQuery.SumAsync(d => d.Quantity, cancellationToken);
            var contributionPercentage = totalSalesAllProducts > 0
                ? (decimal)product.TotalQuantitySold / totalSalesAllProducts * 100
                : 0;

            topSellingProducts.Add(new TopSellingProductResponse
            {
                Rank = rank++,
                ProductCode = productDetails.Code ?? "N/A",
                ProductName = productDetails.ProductName ?? "N/A",
                CategoryName = productDetails.ProductCategory?.CategoryName ?? "N/A",
                BrandName = productDetails.ProductBrand?.BrandName ?? "N/A",
                TotalQuantitySold = product.TotalQuantitySold,
                TotalSalesValue = product.TotalSalesValue,
                AverageUnitPrice = product.AverageUnitPrice,
                OrderCount = product.OrderCount,
                ContributionPercentage = Math.Round(contributionPercentage, 2)
            });
        }

        var dataTable = topSellingProducts.Any()
            ? DataTableUtility.ToDataTable(topSellingProducts)
            : new DataTable("StockDetails");

        return new Dictionary<string, DataTable>
    {
        { "StockDetails", dataTable }
    };
    }

    private async Task<Dictionary<string, string>> GetReportParameters(
        GetTopSellingProductsReportQuery request,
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

        var fromDateTime = request.FromDate.ToDateTime(TimeOnly.MinValue);
        var toDateTime = request.ToDate.ToDateTime(TimeOnly.MaxValue);

        var salesQuery = _salesOrderDetailRepository.GetAsQueryable()
            .Where(d => d.SalesOrder.OrderDate >= fromDateTime &&
                       d.SalesOrder.OrderDate <= toDateTime &&
                       d.SalesOrder.BranchId == request.BranchId);

        var totalProductsSold = await salesQuery.Select(d => d.ProductId).Distinct().CountAsync(cancellationToken);
        var totalQuantitySold = await salesQuery.SumAsync(d => d.Quantity, cancellationToken);
        var totalSalesValue = await salesQuery.SumAsync(d => d.TotalPrice, cancellationToken);

        return new Dictionary<string, string>
    {
        { "BranchName", branchName },
        { "WarehouseName", warehouseName },
        { "FromDate", request.FromDate.ToString("dd/MM/yyyy") },
        { "ToDate", request.ToDate.ToString("dd/MM/yyyy") },
        { "TopCount", request.TopCount.ToString() },
        { "TotalProductsSold", totalProductsSold.ToString() },
        { "TotalQuantitySold", totalQuantitySold.ToString() },
        { "TotalSalesValue", totalSalesValue.ToString("N2") },
        { "GeneratedDate", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") },
        { "ReportTitle", $"Top {request.TopCount} Selling Products - {branchName}" }
    };
    }
}
