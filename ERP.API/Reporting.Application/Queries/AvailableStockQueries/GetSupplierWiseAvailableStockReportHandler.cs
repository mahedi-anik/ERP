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

public class GetSupplierWiseAvailableStockReportHandler(
    ILogger<GetSupplierWiseAvailableStockReportHandler> logger,
    GetSupplierWiseAvailableStockReportValidator validator,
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
    IBaseRepository<Supplier> supplierRepository
) : IRequestHandler<GetSupplierWiseAvailableStockReportQuery, QueryRecordResponse<FileResponse>>
{
    private readonly ILogger<GetSupplierWiseAvailableStockReportHandler> _logger = logger;
    private readonly GetSupplierWiseAvailableStockReportValidator _validator = validator;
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
    private readonly IBaseRepository<Supplier> _supplierRepository = supplierRepository;

    public async Task<QueryRecordResponse<FileResponse>> Handle(
        GetSupplierWiseAvailableStockReportQuery request,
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
                    ReportName: ReportConstant.SupplierWiseAvailableStockReport,
                    ReportType: request.ReportType,
                    lang: null,
                    ReportParameters: await GetReportParameters(request, cancellationToken),
                    DataSources: dataSources
                ));

            var fileResponse = new FileResponse
            {
                ReportName = ReportNameBuilderUtility.GetReportName(
                    $"SupplierWiseAvailableStockReport_{DateTime.Now:yyyyMMddHHmmss}",
                    request.ReportType),
                ReportType = request.ReportType.ToString(),
                Bytes = reportFileByte
            };

            return QueryRecordResponse<FileResponse>.BuildSuccessResponse(
                fileResponse, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating Supplier Wise Available Stock Report");
            return QueryRecordResponse<FileResponse>.BuildErrorResponse(
                ex.Message, _authenticationContextProvider.GetAuthenticationContext().RequestUri);
        }
    }

    private async Task<Dictionary<string, DataTable>> PrepareDataSources(
        GetSupplierWiseAvailableStockReportQuery request,
        CancellationToken cancellationToken)
    {
        // Get all products purchased from this supplier in this branch
        var productIds = await _purchaseOrderDetailRepository
            .GetAsQueryable()
            .Where(d => d.PurchaseOrder.BranchId == request.BranchId &&
                       d.PurchaseOrder.SupplierId == request.SupplierId)
            .Select(d => d.ProductId)
            .Distinct()
            .ToListAsync(cancellationToken);

        var stockDetails = new List<StockDetailResponse>();

        foreach (var productId in productIds)
        {
            var product = await _productRepository.FindAsync(productId);
            if (product == null) continue;

            // Calculate Total Purchased Quantity from this supplier in this branch
            var totalPurchased = await _purchaseOrderDetailRepository
                .GetAsQueryable()
                .Where(d => d.ProductId == productId &&
                           d.PurchaseOrder.BranchId == request.BranchId &&
                           d.PurchaseOrder.SupplierId == request.SupplierId)
                .SumAsync(d => d.Quantity, cancellationToken);

            // Calculate Total Sold Quantity for this product in this branch
            var totalSold = await _salesOrderDetailRepository
                .GetAsQueryable()
                .Where(d => d.ProductId == productId &&
                           d.SalesOrder.BranchId == request.BranchId)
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
                // Get average purchase price from this supplier
                var avgUnitPrice = await _purchaseOrderDetailRepository
                    .GetAsQueryable()
                    .Where(d => d.ProductId == productId &&
                               d.PurchaseOrder.BranchId == request.BranchId &&
                               d.PurchaseOrder.SupplierId == request.SupplierId)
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
        GetSupplierWiseAvailableStockReportQuery request,
        CancellationToken cancellationToken)
    {
        // Get branch name
        var branch = await _branchRepository.FindAsync(request.BranchId);
        string branchName = branch?.BranchName ?? request.BranchId;

        // Get supplier name
        var supplier = await _supplierRepository.FindAsync(request.SupplierId);
        string supplierName = supplier?.SupplierName ?? request.SupplierId;

        // Calculate summary statistics
        var productIds = await _purchaseOrderDetailRepository
            .GetAsQueryable()
            .Where(d => d.PurchaseOrder.BranchId == request.BranchId &&
                       d.PurchaseOrder.SupplierId == request.SupplierId)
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
                           d.PurchaseOrder.SupplierId == request.SupplierId)
                .SumAsync(d => d.Quantity, cancellationToken);

            var totalSold = await _salesOrderDetailRepository
                .GetAsQueryable()
                .Where(d => d.ProductId == productId &&
                           d.SalesOrder.BranchId == request.BranchId)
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
                    .Where(d => d.ProductId == productId &&
                               d.PurchaseOrder.BranchId == request.BranchId &&
                               d.PurchaseOrder.SupplierId == request.SupplierId)
                    .AverageAsync(d => d.UnitPrice ?? 0, cancellationToken);

                totalStockValue += avgUnitPrice * availableStock;
            }
        }

        return new Dictionary<string, string>
        {
            { "BranchName", branchName },
            { "SupplierName", supplierName },
            { "GeneratedDate", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") },
            { "TotalProducts", totalProducts.ToString() },
            { "TotalStockValue", totalStockValue.ToString("N2") },
            { "TotalUnits", totalUnits.ToString() },
            { "ReportTitle", $"Supplier Wise Available Stock Report - {branchName} / {supplierName}" }
        };
    }
}
