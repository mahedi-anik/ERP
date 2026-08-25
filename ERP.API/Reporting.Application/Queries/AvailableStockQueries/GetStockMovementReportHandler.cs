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

public class GetStockMovementReportHandler(
    ILogger<GetStockMovementReportHandler> logger,
    GetStockMovementReportValidator validator,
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
) : IRequestHandler<GetStockMovementReportQuery, QueryRecordResponse<FileResponse>>
{
    private readonly ILogger<GetStockMovementReportHandler> _logger = logger;
    private readonly GetStockMovementReportValidator _validator = validator;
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
        GetStockMovementReportQuery request,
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
                    ReportName: ReportConstant.StockMovementReport,
                    ReportType: request.ReportType,
                    lang: null,
                    ReportParameters: await GetReportParameters(request, cancellationToken),
                    DataSources: dataSources
                ));

            var fileResponse = new FileResponse
            {
                ReportName = ReportNameBuilderUtility.GetReportName(
                    $"StockMovementReport_{request.FromDate:yyyyMMdd}_{request.ToDate:yyyyMMdd}",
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
        GetStockMovementReportQuery request,
        CancellationToken cancellationToken)
    {
        var fromDateTime = request.FromDate.ToDateTime(TimeOnly.MinValue);
        var toDateTime = request.ToDate.ToDateTime(TimeOnly.MaxValue);

        var movements = new List<StockMovementResponse>();

        // 1. Purchase In Movements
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

        var purchases = await purchaseQuery
            .Include(d => d.Product)
            .Include(d => d.PurchaseOrder)
            .ToListAsync(cancellationToken);

        foreach (var purchase in purchases)
        {
            movements.Add(new StockMovementResponse
            {
                MovementDate = purchase.PurchaseOrder.OrderDate,
                DocumentNo = purchase.PurchaseOrder.ChallanNo ?? purchase.PurchaseOrder.SupplierInvoiceNo ?? "N/A",
                MovementType = "Purchase In",
                ProductCode = purchase.Product?.Code ?? "N/A",
                ProductName = purchase.Product?.ProductName ?? "N/A",
                Quantity = purchase.Quantity,
                UnitPrice = purchase.UnitPrice ?? 0,
                TotalAmount = purchase.TotalPrice ?? 0,
                Reference = purchase.PurchaseOrder.Supplier?.SupplierName ?? "N/A"
            });
        }

        // 2. Sales Out Movements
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

        var sales = await salesQuery
            .Include(d => d.Product)
            .Include(d => d.SalesOrder)
            .ToListAsync(cancellationToken);

        foreach (var sale in sales)
        {
            movements.Add(new StockMovementResponse
            {
                MovementDate = sale.SalesOrder.OrderDate,
                DocumentNo = sale.SalesOrder.InvoiceNo ?? "N/A",
                MovementType = "Sales Out",
                ProductCode = sale.Product?.Code ?? "N/A",
                ProductName = sale.Product?.ProductName ?? "N/A",
                Quantity = -sale.Quantity,
                UnitPrice = sale.UnitPrice,
                TotalAmount = -sale.TotalPrice,
                Reference = sale.SalesOrder.Customer?.CustomerName ?? "N/A"
            });
        }

        // 3. Return In Movements (Good condition only)
        var returnQuery = _returnOrderDetailRepository.GetAsQueryable()
            .Where(d => d.ReturnOrder.ReturnDate >= fromDateTime &&
                       d.ReturnOrder.ReturnDate <= toDateTime &&
                       d.ReturnOrder.BranchId == request.BranchId &&
                       d.Condition == ProductCondition.Good &&
                       d.ReturnToInventory == true);

        if (!string.IsNullOrEmpty(request.WarehouseId))
        {
            returnQuery = returnQuery.Where(d => d.ReturnOrder.WarehouseId == request.WarehouseId);
        }
        if (!string.IsNullOrEmpty(request.ProductId))
        {
            returnQuery = returnQuery.Where(d => d.ProductId == request.ProductId);
        }

        var returns = await returnQuery
            .Include(d => d.Product)
            .Include(d => d.ReturnOrder)
            .ToListAsync(cancellationToken);

        foreach (var returnItem in returns)
        {
            movements.Add(new StockMovementResponse
            {
                MovementDate = returnItem.ReturnOrder.ReturnDate,
                DocumentNo = returnItem.ReturnOrder.ReturnNo,
                MovementType = "Return In",
                ProductCode = returnItem.Product?.Code ?? "N/A",
                ProductName = returnItem.Product?.ProductName ?? "N/A",
                Quantity = returnItem.Quantity,
                UnitPrice = returnItem.UnitPrice,
                TotalAmount = returnItem.TotalPrice,
                Reference = returnItem.ReturnOrder.Customer?.CustomerName ?? "N/A"
            });
        }

        // Sort by date
        movements = movements.OrderBy(m => m.MovementDate).ToList();

        var movementDataTable = movements.Any()
            ? DataTableUtility.ToDataTable(movements)
            : new DataTable("StockDetails");

        return new Dictionary<string, DataTable>
        {
            { "StockDetails", movementDataTable }
        };
    }

    private async Task<Dictionary<string, string>> GetReportParameters(
        GetStockMovementReportQuery request,
        CancellationToken cancellationToken)
    {
        // Get names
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

        // Calculate summary
        var fromDateTime = request.FromDate.ToDateTime(TimeOnly.MinValue);
        var toDateTime = request.ToDate.ToDateTime(TimeOnly.MaxValue);

        var totalPurchaseIn = await _purchaseOrderDetailRepository.GetAsQueryable()
            .Where(d => d.PurchaseOrder.OrderDate >= fromDateTime &&
                       d.PurchaseOrder.OrderDate <= toDateTime &&
                       d.PurchaseOrder.BranchId == request.BranchId)
            .SumAsync(d => d.Quantity, cancellationToken);

        var totalSalesOut = await _salesOrderDetailRepository.GetAsQueryable()
            .Where(d => d.SalesOrder.OrderDate >= fromDateTime &&
                       d.SalesOrder.OrderDate <= toDateTime &&
                       d.SalesOrder.BranchId == request.BranchId)
            .SumAsync(d => d.Quantity, cancellationToken);

        var totalReturnIn = await _returnOrderDetailRepository.GetAsQueryable()
            .Where(d => d.ReturnOrder.ReturnDate >= fromDateTime &&
                       d.ReturnOrder.ReturnDate <= toDateTime &&
                       d.ReturnOrder.BranchId == request.BranchId &&
                       d.Condition == ProductCondition.Good &&
                       d.ReturnToInventory == true)
            .SumAsync(d => d.Quantity, cancellationToken);

        var netMovement = totalPurchaseIn - totalSalesOut + totalReturnIn;

        return new Dictionary<string, string>
        {
            { "BranchName", branchName },
            { "WarehouseName", warehouseName },
            { "ProductName", productName },
            { "FromDate", request.FromDate.ToString("dd/MM/yyyy") },
            { "ToDate", request.ToDate.ToString("dd/MM/yyyy") },
            { "TotalPurchaseIn", totalPurchaseIn.ToString() },
            { "TotalSalesOut", totalSalesOut.ToString() },
            { "TotalReturnIn", totalReturnIn.ToString() },
            { "NetMovement", netMovement.ToString() },
            { "GeneratedDate", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") },
            { "ReportTitle", $"Stock Movement Report - {branchName} ({request.FromDate:dd/MM/yyyy} to {request.ToDate:dd/MM/yyyy})" }
        };
    }
}
