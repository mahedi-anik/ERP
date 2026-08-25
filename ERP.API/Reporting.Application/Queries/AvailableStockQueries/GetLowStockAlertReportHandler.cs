using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Application.Utilities;
using Base.Domain.Entities.Company;
using Base.Domain.Entities.InventoryManagement;
using Base.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Reporting.Application.Constants;
using Reporting.Application.DTOs.Responses;
using Reporting.Application.Services.Interface;
using Reporting.Application.Utility;
using System.Data;

namespace Reporting.Application.Queries.AvailableStockQueries;

public class GetLowStockAlertReportHandler(
    ILogger<GetLowStockAlertReportHandler> logger,
    GetLowStockAlertReportValidator validator,
    IAuthenticationContextProvider authenticationContext,
    IReportService reportService,
    IBaseRepository<PurchaseOrder> purchaseOrderRepository,
    IBaseRepository<PurchaseOrderDetail> purchaseOrderDetailRepository,
    IBaseRepository<SalesOrder> salesOrderRepository,
    IBaseRepository<SalesOrderDetail> salesOrderDetailRepository,
    IBaseRepository<ReturnOrder> returnOrderRepository,
    IBaseRepository<ReturnOrderDetail> returnOrderDetailRepository,
    IBaseRepository<Product> productRepository,
    IBaseRepository<Branch> branchRepository,
    IBaseRepository<Warehouse> warehouseRepository
) : IRequestHandler<GetLowStockAlertReportQuery, QueryRecordResponse<FileResponse>>
{
    private readonly ILogger<GetLowStockAlertReportHandler> _logger = logger;
    private readonly GetLowStockAlertReportValidator _validator = validator;
    private readonly IReportService _reportService = reportService;
    private readonly IAuthenticationContextProvider _authenticationContextProvider = authenticationContext;

    private readonly IBaseRepository<PurchaseOrder> _purchaseOrderRepository = purchaseOrderRepository;
    private readonly IBaseRepository<PurchaseOrderDetail> _purchaseOrderDetailRepository = purchaseOrderDetailRepository;
    private readonly IBaseRepository<SalesOrder> _salesOrderRepository = salesOrderRepository;
    private readonly IBaseRepository<SalesOrderDetail> _salesOrderDetailRepository = salesOrderDetailRepository;
    private readonly IBaseRepository<ReturnOrder> _returnOrderRepository = returnOrderRepository;
    private readonly IBaseRepository<ReturnOrderDetail> _returnOrderDetailRepository = returnOrderDetailRepository;
    private readonly IBaseRepository<Product> _productRepository = productRepository;
    private readonly IBaseRepository<Branch> _branchRepository = branchRepository;
    private readonly IBaseRepository<Warehouse> _warehouseRepository = warehouseRepository;

    public async Task<QueryRecordResponse<FileResponse>> Handle(
        GetLowStockAlertReportQuery request,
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
                    ReportName: ReportConstant.LowStockAlertReport,
                    ReportType: request.ReportType,
                    lang: null,
                    ReportParameters: await GetReportParameters(request, cancellationToken),
                    DataSources: dataSources
                ));

            var fileResponse = new FileResponse
            {
                ReportName = ReportNameBuilderUtility.GetReportName(
                    $"LowStockAlertReport_{DateTime.Now:yyyyMMddHHmmss}",
                    request.ReportType),
                ReportType = request.ReportType.ToString(),
                Bytes = reportFileByte
            };

            return QueryRecordResponse<FileResponse>.BuildSuccessResponse(
                fileResponse, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating Low Stock Alert Report");
            return QueryRecordResponse<FileResponse>.BuildErrorResponse(
                ex.Message, _authenticationContextProvider.GetAuthenticationContext().RequestUri);
        }
    }

    private async Task<Dictionary<string, DataTable>> PrepareDataSources(
    GetLowStockAlertReportQuery request,
    CancellationToken cancellationToken)
    {
        // Get all products with their current stock
        var productPurchases = await _purchaseOrderDetailRepository.GetAsQueryable()
            .Where(d => d.PurchaseOrder.BranchId == request.BranchId)
            .GroupBy(d => d.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                TotalPurchased = g.Sum(d => d.Quantity),
                AvgUnitPrice = g.Average(d => d.UnitPrice ?? 0)
            })
            .ToListAsync(cancellationToken);

        var productSales = await _salesOrderDetailRepository.GetAsQueryable()
            .Where(d => d.SalesOrder.BranchId == request.BranchId)
            .GroupBy(d => d.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                TotalSold = g.Sum(d => d.Quantity)
            })
            .ToListAsync(cancellationToken);

        var productReturns = await _returnOrderDetailRepository.GetAsQueryable()
            .Where(d => d.ReturnOrder.BranchId == request.BranchId &&
                       d.Condition == ProductCondition.Good &&
                       d.ReturnToInventory == true)
            .GroupBy(d => d.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                TotalReturned = g.Sum(d => d.Quantity)
            })
            .ToListAsync(cancellationToken);

        var lowStockProducts = new List<LowStockAlertResponse>();

        foreach (var purchase in productPurchases)
        {
            var product = await _productRepository.FindAsync(purchase.ProductId);
            if (product == null) continue;

            var totalSold = productSales.FirstOrDefault(s => s.ProductId == purchase.ProductId)?.TotalSold ?? 0;
            var totalReturned = productReturns.FirstOrDefault(r => r.ProductId == purchase.ProductId)?.TotalReturned ?? 0;

            var availableStock = purchase.TotalPurchased - totalSold + totalReturned;

            // Check if stock is below threshold
            if (availableStock <= request.MinimumStockThreshold)
            {
                lowStockProducts.Add(new LowStockAlertResponse
                {
                    ProductCode = product.Code ?? "N/A",
                    ProductName = product.ProductName ?? "N/A",
                    CategoryName = product.ProductCategory?.CategoryName ?? "N/A",
                    CurrentStock = availableStock,
                    MinimumThreshold = request.MinimumStockThreshold,
                    AverageUnitPrice = purchase.AvgUnitPrice,
                    StockValue = purchase.AvgUnitPrice * availableStock,
                    Status = availableStock <= 0 ? "Out of Stock" : "Low Stock",
                    RecommendedOrder = request.MinimumStockThreshold - availableStock + 5 // Order to reach threshold + 5
                });
            }
        }

        lowStockProducts = lowStockProducts
            .OrderBy(x => x.CurrentStock)
            .ThenBy(x => x.ProductName)
            .ToList();

        var stockDataTable = lowStockProducts.Any()
            ? DataTableUtility.ToDataTable(lowStockProducts)
            : new DataTable("StockDetails");

        return new Dictionary<string, DataTable>
    {
        { "StockDetails", stockDataTable }
    };
    }

    private async Task<Dictionary<string, string>> GetReportParameters(
    GetLowStockAlertReportQuery request,
    CancellationToken cancellationToken)
    {
        // Get branch name
        var branch = await _branchRepository.FindAsync(request.BranchId);
        string branchName = branch?.BranchName ?? request.BranchId;

        // Get warehouse name
        string warehouseName = "All Warehouses";
        if (!string.IsNullOrEmpty(request.WarehouseId))
        {
            var warehouse = await _warehouseRepository.FindAsync(request.WarehouseId);
            warehouseName = warehouse?.WarehouseName ?? request.WarehouseId;
        }

        // Calculate summary statistics
        var purchaseQuery = _purchaseOrderDetailRepository.GetAsQueryable()
            .Where(d => d.PurchaseOrder.BranchId == request.BranchId);

        if (!string.IsNullOrEmpty(request.WarehouseId))
        {
            purchaseQuery = purchaseQuery.Where(d => d.PurchaseOrder.WarehouseId == request.WarehouseId);
        }

        var productPurchases = await purchaseQuery
            .GroupBy(d => d.ProductId)
            .Select(g => new { ProductId = g.Key, TotalPurchased = g.Sum(d => d.Quantity) })
            .ToListAsync(cancellationToken);

        var salesQuery = _salesOrderDetailRepository.GetAsQueryable()
            .Where(d => d.SalesOrder.BranchId == request.BranchId);

        if (!string.IsNullOrEmpty(request.WarehouseId))
        {
            salesQuery = salesQuery.Where(d => d.WareHouseId == request.WarehouseId);
        }

        var productSales = await salesQuery
            .GroupBy(d => d.ProductId)
            .Select(g => new { ProductId = g.Key, TotalSold = g.Sum(d => d.Quantity) })
            .ToListAsync(cancellationToken);

        var returnQuery = _returnOrderDetailRepository.GetAsQueryable()
            .Where(d => d.ReturnOrder.BranchId == request.BranchId &&
                       d.Condition == ProductCondition.Good &&
                       d.ReturnToInventory == true);

        if (!string.IsNullOrEmpty(request.WarehouseId))
        {
            returnQuery = returnQuery.Where(d => d.ReturnOrder.WarehouseId == request.WarehouseId);
        }

        var productReturns = await returnQuery
            .GroupBy(d => d.ProductId)
            .Select(g => new { ProductId = g.Key, TotalReturned = g.Sum(d => d.Quantity) })
            .ToListAsync(cancellationToken);

        int lowStockCount = 0;
        int outOfStockCount = 0;
        decimal totalStockValueAtRisk = 0;

        foreach (var purchase in productPurchases)
        {
            var totalSold = productSales.FirstOrDefault(s => s.ProductId == purchase.ProductId)?.TotalSold ?? 0;
            var totalReturned = productReturns.FirstOrDefault(r => r.ProductId == purchase.ProductId)?.TotalReturned ?? 0;
            var availableStock = purchase.TotalPurchased - totalSold + totalReturned;

            // Check if stock is below the minimum threshold from request
            if (availableStock <= request.MinimumStockThreshold)
            {
                lowStockCount++;
                if (availableStock <= 0) outOfStockCount++;

                var avgUnitPrice = await _purchaseOrderDetailRepository
                    .GetAsQueryable()
                    .Where(d => d.ProductId == purchase.ProductId &&
                               d.PurchaseOrder.BranchId == request.BranchId)
                    .AverageAsync(d => d.UnitPrice ?? 0, cancellationToken);

                totalStockValueAtRisk += avgUnitPrice * availableStock;
            }
        }

        return new Dictionary<string, string>
    {
        { "BranchName", branchName },
        { "WarehouseName", warehouseName },
        { "MinimumStockThreshold", request.MinimumStockThreshold.ToString() },
        { "GeneratedDate", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") },
        { "LowStockCount", lowStockCount.ToString() },
        { "OutOfStockCount", outOfStockCount.ToString() },
        { "TotalStockValueAtRisk", totalStockValueAtRisk.ToString("N2") },
        { "ReportTitle", $"Low Stock Alert Report - {branchName} (Threshold: {request.MinimumStockThreshold})" }
    };
    }
}
