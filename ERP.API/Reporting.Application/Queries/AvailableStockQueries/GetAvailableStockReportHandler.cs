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

public class GetAvailableStockReportHandler(
    ILogger<GetAvailableStockReportHandler> logger,
    GetAvailableStockReportValidator validator,
    IAuthenticationContextProvider authenticationContext,
    IReportService reportService,
    IBaseRepository<PurchaseOrder> purchaseOrderRepository,
    IBaseRepository<PurchaseOrderDetail> purchaseOrderDetailRepository,
    IBaseRepository<SalesOrder> salesOrderRepository,
    IBaseRepository<SalesOrderDetail> salesOrderDetailRepository,
    IBaseRepository<ReturnOrder> returnOrderRepository,
    IBaseRepository<ReturnOrderDetail> returnOrderDetailRepository,
    IBaseRepository<Product> productRepository,
    IBaseRepository<Branch> branchRepository
) : IRequestHandler<GetAvailableStockReportQuery, QueryRecordResponse<FileResponse>>
{
    private readonly ILogger<GetAvailableStockReportHandler> _logger = logger;
    private readonly GetAvailableStockReportValidator _validator = validator;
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

    public async Task<QueryRecordResponse<FileResponse>> Handle(
        GetAvailableStockReportQuery request,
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
                    ReportName: ReportConstant.AvailableStockReport,
                    ReportType: request.ReportType,
                    lang: null,
                    ReportParameters: await GetReportParameters(request, cancellationToken),
                    DataSources: dataSources
                ));

            var fileResponse = new FileResponse
            {
                ReportName = ReportNameBuilderUtility.GetReportName(
                    $"AvailableStockReport_{DateTime.Now:yyyyMMddHHmmss}",
                    request.ReportType),
                ReportType = request.ReportType.ToString(),
                Bytes = reportFileByte
            };

            return QueryRecordResponse<FileResponse>.BuildSuccessResponse(
                fileResponse, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating Available Stock Report");
            return QueryRecordResponse<FileResponse>.BuildErrorResponse(
                ex.Message, _authenticationContextProvider.GetAuthenticationContext().RequestUri);
        }
    }

    private async Task<Dictionary<string, DataTable>> PrepareDataSources(
        GetAvailableStockReportQuery request,
        CancellationToken cancellationToken)
    {
        // Get all products that have been purchased in this branch
        var productIds = await _purchaseOrderDetailRepository
            .GetAsQueryable()
            .Where(d => d.PurchaseOrder.BranchId == request.BranchId)
            .Select(d => d.ProductId)
            .Distinct()
            .ToListAsync(cancellationToken);

        var stockDetails = new List<StockDetailResponse>();

        foreach (var productId in productIds)
        {
            var product = await _productRepository.FindAsync(productId);
            if (product == null) continue;

            // Calculate Total Purchased Quantity for this product in this branch
            var totalPurchased = await _purchaseOrderDetailRepository
                .GetAsQueryable()
                .Where(d => d.ProductId == productId && d.PurchaseOrder.BranchId == request.BranchId)
                .SumAsync(d => d.Quantity, cancellationToken);

            // Calculate Total Sold Quantity for this product in this branch
            var totalSold = await _salesOrderDetailRepository
                .GetAsQueryable()
                .Where(d => d.ProductId == productId && d.SalesOrder.BranchId == request.BranchId)
                .SumAsync(d => d.Quantity, cancellationToken);

            // Calculate Total Returned Quantity (Good condition only) for this product in this branch
            var totalReturned = await _returnOrderDetailRepository
                .GetAsQueryable()
                .Where(d => d.ProductId == productId &&
                           d.ReturnOrder.BranchId == request.BranchId &&
                           d.Condition == ProductCondition.Good &&
                           d.ReturnToInventory == true)
                .SumAsync(d => d.Quantity, cancellationToken);

            var availableStock = totalPurchased - totalSold + totalReturned;

            if (availableStock > 0)
            {
                // Get average purchase price (for valuation)
                var avgUnitPrice = await _purchaseOrderDetailRepository
                    .GetAsQueryable()
                    .Where(d => d.ProductId == productId && d.PurchaseOrder.BranchId == request.BranchId)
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
        GetAvailableStockReportQuery request,
        CancellationToken cancellationToken)
    {
        // Get branch name
        var branch = await _branchRepository.FindAsync(request.BranchId);
        string branchName = branch?.BranchName ?? request.BranchId;

        // Calculate summary statistics
        var productIds = await _purchaseOrderDetailRepository
            .GetAsQueryable()
            .Where(d => d.PurchaseOrder.BranchId == request.BranchId)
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
                .Where(d => d.ProductId == productId && d.PurchaseOrder.BranchId == request.BranchId)
                .SumAsync(d => d.Quantity, cancellationToken);

            var totalSold = await _salesOrderDetailRepository
                .GetAsQueryable()
                .Where(d => d.ProductId == productId && d.SalesOrder.BranchId == request.BranchId)
                .SumAsync(d => d.Quantity, cancellationToken);

            var totalReturned = await _returnOrderDetailRepository
                .GetAsQueryable()
                .Where(d => d.ProductId == productId &&
                           d.ReturnOrder.BranchId == request.BranchId &&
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
                    .Where(d => d.ProductId == productId && d.PurchaseOrder.BranchId == request.BranchId)
                    .AverageAsync(d => d.UnitPrice ?? 0, cancellationToken);

                totalStockValue += avgUnitPrice * availableStock;
            }
        }

        return new Dictionary<string, string>
        {
            { "BranchName", branchName },
            { "GeneratedDate", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") },
            { "TotalProducts", totalProducts.ToString() },
            { "TotalStockValue", totalStockValue.ToString("N2") },
            { "TotalUnits", totalUnits.ToString() },
            { "ReportTitle", $"Available Stock Report - {branchName}" }
        };
    }
}