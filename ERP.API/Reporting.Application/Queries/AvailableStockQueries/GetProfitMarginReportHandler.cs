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
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reporting.Application.Queries.AvailableStockQueries;

public class GetProfitMarginReportHandler(
    ILogger<GetProfitMarginReportHandler> logger,
    GetProfitMarginReportValidator validator,
    IAuthenticationContextProvider authenticationContext,
    IReportService reportService,
    IBaseRepository<PurchaseOrder> purchaseOrderRepository,
    IBaseRepository<PurchaseOrderDetail> purchaseOrderDetailRepository,
    IBaseRepository<SalesOrder> salesOrderRepository,
    IBaseRepository<SalesOrderDetail> salesOrderDetailRepository,
    IBaseRepository<Product> productRepository,
    IBaseRepository<Branch> branchRepository,
    IBaseRepository<Warehouse> warehouseRepository
) : IRequestHandler<GetProfitMarginReportQuery, QueryRecordResponse<FileResponse>>
{
    private readonly ILogger<GetProfitMarginReportHandler> _logger = logger;
    private readonly GetProfitMarginReportValidator _validator = validator;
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
        GetProfitMarginReportQuery request,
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
                    ReportName: ReportConstant.ProfitMarginReport,
                    ReportType: request.ReportType,
                    lang: null,
                    ReportParameters: await GetReportParameters(request, cancellationToken),
                    DataSources: dataSources
                ));

            var fileResponse = new FileResponse
            {
                ReportName = ReportNameBuilderUtility.GetReportName(
                    $"ProfitMarginReport_{request.FromDate:yyyyMMdd}_{request.ToDate:yyyyMMdd}",
                    request.ReportType),
                ReportType = request.ReportType.ToString(),
                Bytes = reportFileByte
            };

            return QueryRecordResponse<FileResponse>.BuildSuccessResponse(
                fileResponse, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating Profit Margin Report");
            return QueryRecordResponse<FileResponse>.BuildErrorResponse(
                ex.Message, _authenticationContextProvider.GetAuthenticationContext().RequestUri);
        }
    }

    private async Task<Dictionary<string, DataTable>> PrepareDataSources(
        GetProfitMarginReportQuery request,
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
        if (!string.IsNullOrEmpty(request.ProductId))
        {
            salesQuery = salesQuery.Where(d => d.ProductId == request.ProductId);
        }

        // Get sales data grouped by product
        var salesData = await salesQuery
            .GroupBy(d => d.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                TotalQuantitySold = g.Sum(d => d.Quantity),
                TotalSalesValue = g.Sum(d => d.TotalPrice),
                TotalDiscount = g.Sum(d => d.Discount),
                TotalVAT = g.Sum(d => d.TotalVAT),
                AverageSellingPrice = g.Average(d => d.UnitPrice)
            })
            .ToListAsync(cancellationToken);

        // Get purchase costs for products
        var profitMargins = new List<ProfitMarginResponse>();

        foreach (var sale in salesData)
        {
            var product = await _productRepository.FindAsync(sale.ProductId);
            if (product == null) continue;

            // Get average purchase cost for this product
            var avgPurchaseCost = await _purchaseOrderDetailRepository
                .GetAsQueryable()
                .Where(d => d.ProductId == sale.ProductId &&
                           d.PurchaseOrder.BranchId == request.BranchId)
                .AverageAsync(d => d.UnitPrice ?? 0, cancellationToken);

            if (avgPurchaseCost == 0) continue;

            // Calculate profit metrics
            var totalCost = avgPurchaseCost * sale.TotalQuantitySold;
            var grossProfit = sale.TotalSalesValue - totalCost;
            var netProfit = grossProfit - sale.TotalDiscount;
            var profitMarginPercentage = sale.TotalSalesValue > 0
                ? (grossProfit / sale.TotalSalesValue) * 100
                : 0;
            var netMarginPercentage = sale.TotalSalesValue > 0
                ? (netProfit / sale.TotalSalesValue) * 100
                : 0;


            profitMargins.Add(new ProfitMarginResponse
            {
                ProductCode = product.Code ?? "N/A",
                ProductName = product.ProductName ?? "N/A",
                CategoryName = product.ProductCategory?.CategoryName ?? "N/A",
                BrandName = product.ProductBrand?.BrandName ?? "N/A",
                TotalQuantitySold = sale.TotalQuantitySold,
                AverageSellingPrice = sale.AverageSellingPrice,
                AveragePurchaseCost = avgPurchaseCost,
                TotalSalesValue = sale.TotalSalesValue,
                TotalCost = totalCost,
                GrossProfit = grossProfit,
                TotalDiscount = sale.TotalDiscount,
                NetProfit = netProfit,
                ProfitMarginPercentage = Math.Round(profitMarginPercentage, 2),
                NetMarginPercentage = Math.Round(netMarginPercentage, 2)
            });
        }

        // Order by profit margin percentage descending
        profitMargins = profitMargins
            .OrderByDescending(x => x.ProfitMarginPercentage)
            .ToList();

        var dataTable = profitMargins.Any()
            ? DataTableUtility.ToDataTable(profitMargins)
            : new DataTable("StockDetails");

        return new Dictionary<string, DataTable>
        {
            { "StockDetails", dataTable }
        };
    }

    private async Task<Dictionary<string, string>> GetReportParameters(
        GetProfitMarginReportQuery request,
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

        // Calculate summary statistics
        var salesQuery = _salesOrderDetailRepository.GetAsQueryable()
            .Where(d => d.SalesOrder.OrderDate >= fromDateTime &&
                       d.SalesOrder.OrderDate <= toDateTime &&
                       d.SalesOrder.BranchId == request.BranchId);

        if (!string.IsNullOrEmpty(request.WarehouseId))
        {
            salesQuery = salesQuery.Where(d => d.WareHouseId == request.WarehouseId);
        }

        var totalSalesValue = await salesQuery.SumAsync(d => d.TotalPrice, cancellationToken);
        var totalDiscount = await salesQuery.SumAsync(d => d.Discount, cancellationToken);
        var totalQuantity = await salesQuery.SumAsync(d => d.Quantity, cancellationToken);

        // Calculate total cost
        var productIds = await salesQuery.Select(d => d.ProductId).Distinct().ToListAsync(cancellationToken);
        decimal totalCost = 0;

        foreach (var productId in productIds)
        {
            var avgPurchaseCost = await _purchaseOrderDetailRepository
                .GetAsQueryable()
                .Where(d => d.ProductId == productId && d.PurchaseOrder.BranchId == request.BranchId)
                .AverageAsync(d => d.UnitPrice ?? 0, cancellationToken);

            var quantitySold = await salesQuery.Where(d => d.ProductId == productId).SumAsync(d => d.Quantity, cancellationToken);
            totalCost += avgPurchaseCost * quantitySold;
        }

        var grossProfit = totalSalesValue - totalCost;
        var netProfit = grossProfit - totalDiscount;
        var overallProfitMargin = totalSalesValue > 0 ? (grossProfit / totalSalesValue) * 100 : 0;

        return new Dictionary<string, string>
        {
            { "BranchName", branchName },
            { "WarehouseName", warehouseName },
            { "ProductName", productName },
            { "FromDate", request.FromDate.ToString("dd/MM/yyyy") },
            { "ToDate", request.ToDate.ToString("dd/MM/yyyy") },
            { "TotalSalesValue", totalSalesValue.ToString("N2") },
            { "TotalCost", totalCost.ToString("N2") },
            { "TotalDiscount", totalDiscount.ToString("N2") },
            { "GrossProfit", grossProfit.ToString("N2") },
            { "NetProfit", netProfit.ToString("N2") },
            { "OverallProfitMargin", Math.Round(overallProfitMargin, 2).ToString() + "%" },
            { "TotalQuantitySold", totalQuantity.ToString() },
            { "GeneratedDate", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") },
            { "ReportTitle", $"Profit Margin Report - {branchName}" }
        };
    }
}
