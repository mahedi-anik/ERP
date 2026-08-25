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

public class GetWarehouseWiseAvailableStockReportHandler(
    ILogger<GetWarehouseWiseAvailableStockReportHandler> logger,
    GetWarehouseWiseAvailableStockReportValidator validator,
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
) : IRequestHandler<GetWarehouseWiseAvailableStockReportQuery, QueryRecordResponse<FileResponse>>
{
    private readonly ILogger<GetWarehouseWiseAvailableStockReportHandler> _logger = logger;
    private readonly GetWarehouseWiseAvailableStockReportValidator _validator = validator;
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
        GetWarehouseWiseAvailableStockReportQuery request,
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
                    ReportName: ReportConstant.WarehouseWiseAvailableStockReport,
                    ReportType: request.ReportType,
                    lang: null,
                    ReportParameters: await GetReportParameters(request, cancellationToken),
                    DataSources: dataSources
                ));

            var fileResponse = new FileResponse
            {
                ReportName = ReportNameBuilderUtility.GetReportName(
                    $"WarehouseWiseAvailableStockReport_{DateTime.Now:yyyyMMddHHmmss}",
                    request.ReportType),
                ReportType = request.ReportType.ToString(),
                Bytes = reportFileByte
            };

            return QueryRecordResponse<FileResponse>.BuildSuccessResponse(
                fileResponse, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating Warehouse Wise Available Stock Report");
            return QueryRecordResponse<FileResponse>.BuildErrorResponse(
                ex.Message, _authenticationContextProvider.GetAuthenticationContext().RequestUri);
        }
    }

    private async Task<Dictionary<string, DataTable>> PrepareDataSources(
        GetWarehouseWiseAvailableStockReportQuery request,
        CancellationToken cancellationToken)
    {
        // Get all products that have been purchased in this branch and warehouse
        var productIds = await _purchaseOrderDetailRepository
            .GetAsQueryable()
            .Where(d => d.PurchaseOrder.BranchId == request.BranchId &&
                       d.PurchaseOrder.WarehouseId == request.WarehouseId)
            .Select(d => d.ProductId)
            .Distinct()
            .ToListAsync(cancellationToken);

        var stockDetails = new List<StockDetailResponse>();

        foreach (var productId in productIds)
        {
            var product = await _productRepository.FindAsync(productId);
            if (product == null) continue;

            // Calculate Total Purchased Quantity for this product in this branch & warehouse
            var totalPurchased = await _purchaseOrderDetailRepository
                .GetAsQueryable()
                .Where(d => d.ProductId == productId &&
                           d.PurchaseOrder.BranchId == request.BranchId &&
                           d.PurchaseOrder.WarehouseId == request.WarehouseId)
                .SumAsync(d => d.Quantity, cancellationToken);

            // Calculate Total Sold Quantity for this product in this branch & warehouse
            // Note: SalesOrderDetail has WarehouseId field
            var totalSold = await _salesOrderDetailRepository
                .GetAsQueryable()
                .Where(d => d.ProductId == productId &&
                           d.WareHouseId == request.WarehouseId &&
                           d.SalesOrder.BranchId == request.BranchId)
                .SumAsync(d => d.Quantity, cancellationToken);

            // Calculate Total Returned Quantity (Good condition only) for this product in this branch & warehouse
            var totalReturned = await _returnOrderDetailRepository
                .GetAsQueryable()
                .Where(d => d.ProductId == productId &&
                           d.ReturnOrder.BranchId == request.BranchId &&
                           d.ReturnOrder.WarehouseId == request.WarehouseId &&
                           d.Condition == ProductCondition.Good &&
                           d.ReturnToInventory == true)
                .SumAsync(d => d.Quantity, cancellationToken);

            var availableStock = totalPurchased - totalSold + totalReturned;

            if (availableStock > 0)
            {
                // Get average purchase price (for valuation)
                var avgUnitPrice = await _purchaseOrderDetailRepository
                    .GetAsQueryable()
                    .Where(d => d.ProductId == productId &&
                               d.PurchaseOrder.BranchId == request.BranchId &&
                               d.PurchaseOrder.WarehouseId == request.WarehouseId)
                    .AverageAsync(d => d.UnitPrice ?? 0, cancellationToken);

                stockDetails.Add(new StockDetailResponse
                {
                    ProductCode = product.Code ?? "N/A",
                    ProductName = product.ProductName,
                    TotalPurchased = totalPurchased,
                    TotalSold = totalSold,
                    TotalReturned = totalReturned,
                    AvailableStock = availableStock,
                    AverageUnitPrice = avgUnitPrice,
                    TotalValue = avgUnitPrice * availableStock
                });
            }
        }

        var stockDataTable = stockDetails.Any()
            ? DataTableUtility.ToDataTable(stockDetails)
            : new DataTable("StockDetails");

        return new Dictionary<string, DataTable>
        {
            { "StockDetails", stockDataTable }
        };
    }

    private async Task<Dictionary<string, string>> GetReportParameters(
        GetWarehouseWiseAvailableStockReportQuery request,
        CancellationToken cancellationToken)
    {
        // Get branch name
        var branch = await _branchRepository.FindAsync(request.BranchId);
        string branchName = branch?.BranchName ?? request.BranchId;

        // Get warehouse name
        var warehouse = await _warehouseRepository.FindAsync(request.WarehouseId);
        string warehouseName = warehouse?.WarehouseName ?? request.WarehouseId;

        // Calculate summary statistics
        var productIds = await _purchaseOrderDetailRepository
            .GetAsQueryable()
            .Where(d => d.PurchaseOrder.BranchId == request.BranchId &&
                       d.PurchaseOrder.WarehouseId == request.WarehouseId)
            .Select(d => d.ProductId)
            .Distinct()
            .ToListAsync(cancellationToken);

        int totalProducts = 0;
        decimal totalStockValue = 0;
        int totalUnits = 0;

        foreach (var productId in productIds)
        {
            var totalPurchased = await _purchaseOrderDetailRepository
                .GetAsQueryable()
                .Where(d => d.ProductId == productId &&
                           d.PurchaseOrder.BranchId == request.BranchId &&
                           d.PurchaseOrder.WarehouseId == request.WarehouseId)
                .SumAsync(d => d.Quantity, cancellationToken);

            var totalSold = await _salesOrderDetailRepository
                .GetAsQueryable()
                .Where(d => d.ProductId == productId &&
                           d.WareHouseId == request.WarehouseId &&
                           d.SalesOrder.BranchId == request.BranchId)
                .SumAsync(d => d.Quantity, cancellationToken);

            var totalReturned = await _returnOrderDetailRepository
                .GetAsQueryable()
                .Where(d => d.ProductId == productId &&
                           d.ReturnOrder.BranchId == request.BranchId &&
                           d.ReturnOrder.WarehouseId == request.WarehouseId &&
                           d.Condition == ProductCondition.Good &&
                           d.ReturnToInventory == true)
                .SumAsync(d => d.Quantity, cancellationToken);

            var availableStock = totalPurchased - totalSold + totalReturned;

            if (availableStock > 0)
            {
                totalProducts++;
                totalUnits += availableStock;

                var avgUnitPrice = await _purchaseOrderDetailRepository
                    .GetAsQueryable()
                    .Where(d => d.ProductId == productId &&
                               d.PurchaseOrder.BranchId == request.BranchId &&
                               d.PurchaseOrder.WarehouseId == request.WarehouseId)
                    .AverageAsync(d => d.UnitPrice ?? 0, cancellationToken);

                totalStockValue += avgUnitPrice * availableStock;
            }
        }

        return new Dictionary<string, string>
        {
            { "BranchName", branchName },
            { "WarehouseName", warehouseName },
            { "GeneratedDate", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") },
            { "TotalProducts", totalProducts.ToString() },
            { "TotalStockValue", totalStockValue.ToString("N2") },
            { "TotalUnits", totalUnits.ToString() },
            { "ReportTitle", $"Warehouse Wise Available Stock Report - {branchName} / {warehouseName}" }
        };
    }
}
