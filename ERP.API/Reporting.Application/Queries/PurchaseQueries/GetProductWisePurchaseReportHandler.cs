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

namespace Reporting.Application.Queries.PurchaseQueries;

public class GetProductDateWisePurchaseReportHandler(
    ILogger<GetProductDateWisePurchaseReportHandler> logger,
    GetProductDateWisePurchaseReportValidator validator,
    IAuthenticationContextProvider authenticationContext,
    IReportService reportService,
    IBaseRepository<PurchaseOrder> purchaseOrderRepository,
    IBaseRepository<PurchaseOrderDetail> purchaseOrderDetailRepository,
    IBaseRepository<Product> productRepository,
    IBaseRepository<Supplier> supplierRepository,
    IBaseRepository<Branch> branchRepository,
    IBaseRepository<Warehouse> warehouseRepository
) : IRequestHandler<GetProductDateWisePurchaseReportQuery, QueryRecordResponse<FileResponse>>
{
    private readonly ILogger<GetProductDateWisePurchaseReportHandler> _logger = logger;
    private readonly GetProductDateWisePurchaseReportValidator _validator = validator;
    private readonly IReportService _reportService = reportService;
    private readonly IAuthenticationContextProvider _authenticationContextProvider = authenticationContext;

    private readonly IBaseRepository<PurchaseOrder> _purchaseOrderRepository = purchaseOrderRepository;
    private readonly IBaseRepository<PurchaseOrderDetail> _purchaseOrderDetailRepository = purchaseOrderDetailRepository;
    private readonly IBaseRepository<Product> _productRepository = productRepository;
    private readonly IBaseRepository<Supplier> _supplierRepository = supplierRepository;
    private readonly IBaseRepository<Branch> _branchRepository = branchRepository;
    private readonly IBaseRepository<Warehouse> _warehouseRepository = warehouseRepository;

    public async Task<QueryRecordResponse<FileResponse>> Handle(
        GetProductDateWisePurchaseReportQuery request,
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
                    ReportName: ReportConstant.ProductDateWisePurchaseReport,
                    ReportType: request.ReportType,
                    lang: null,
                    ReportParameters: await GetReportParameters(request, cancellationToken),
                    DataSources: dataSources
                ));

            var fileResponse = new FileResponse
            {
                ReportName = ReportNameBuilderUtility.GetReportName(
                    $"ProductDateWisePurchaseReport_{request.FromDate:yyyyMMdd}_{request.ToDate:yyyyMMdd}",
                    request.ReportType),
                ReportType = request.ReportType.ToString(),
                Bytes = reportFileByte
            };

            return QueryRecordResponse<FileResponse>.BuildSuccessResponse(
                fileResponse, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating Product Date Wise Purchase Report");
            return QueryRecordResponse<FileResponse>.BuildErrorResponse(
                ex.Message, _authenticationContextProvider.GetAuthenticationContext().RequestUri);
        }
    }

    private async Task<Dictionary<string, DataTable>> PrepareDataSources(
        GetProductDateWisePurchaseReportQuery request,
        CancellationToken cancellationToken)
    {
        var fromDateTime = request.FromDate.ToDateTime(TimeOnly.MinValue);
        var toDateTime = request.ToDate.ToDateTime(TimeOnly.MaxValue);

        // Build efficient query with Includes (Join in one go)
        var query = _purchaseOrderRepository.GetAsQueryable(
            filter: po => po.OrderDate >= fromDateTime && po.OrderDate <= toDateTime);

        if (!string.IsNullOrEmpty(request.BranchId))
        {
            query = query.Where(po => po.BranchId == request.BranchId);
        }

        if (!string.IsNullOrEmpty(request.ProductId))
        {
            query = query.Where(po => po.PurchaseOrderDetails
                .Any(detail => detail.ProductId == request.ProductId));
        }

        // Eager loading
        var purchaseOrders = await query
            .Include(po => po.PurchaseOrderDetails)
                 .ThenInclude(detail => detail.Product)
            .Include(po => po.Branch)
            .Include(po => po.Supplier)
            .Include(po => po.Warehouse)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        // Now build response list
        var purchaseDetails = new List<PurchaseOrderDetailResponse>();

        foreach (var order in purchaseOrders)
        {
            foreach (var detail in order.PurchaseOrderDetails ?? Enumerable.Empty<PurchaseOrderDetail>())
            {
                // Apply product filter at detail level (if provided)
                if (!string.IsNullOrEmpty(request.ProductId) && detail.ProductId != request.ProductId)
                    continue;

                purchaseDetails.Add(new PurchaseOrderDetailResponse
                {
                    OrderDate = order.OrderDate,
                    ChallanNo = order.ChallanNo ?? "N/A",
                    SupplierInvoiceNo = order.SupplierInvoiceNo ?? "N/A",
                    SupplierName = order.Supplier?.SupplierName ?? "N/A",
                    BranchName = order.Branch?.BranchName ?? "N/A",
                    WarehouseName = order.Warehouse?.WarehouseName ?? "N/A",
                    ProductCode = detail.Product?.Code ?? "N/A",           // Note: Product not yet included
                    ProductName = detail.Product?.ProductName ?? "N/A",
                    Quantity = detail.Quantity,
                    UnitPrice = detail.UnitPrice ?? 0,
                    TotalPrice = detail.TotalPrice ?? 0,
                    UnitVAT = detail.UnitVAT ?? 0,
                    TotalVAT = detail.TotalVAT ?? 0,
                    PurchaseType = order.PurchaseType ?? "N/A",
                    LCNo = order.LCNo ?? "N/A"
                });
            }
        }

        var purchaseDetailsDataTable = purchaseDetails.Any()
            ? DataTableUtility.ToDataTable(purchaseDetails)
            : new DataTable("PurchaseDetails");

        return new Dictionary<string, DataTable>
        {
            { "PurchaseDetails", purchaseDetailsDataTable }
        };
    }

    private async Task<Dictionary<string, string>> GetReportParameters(
    GetProductDateWisePurchaseReportQuery request,
    CancellationToken cancellationToken)
    {
        var fromDateTime = request.FromDate.ToDateTime(TimeOnly.MinValue);
        var toDateTime = request.ToDate.ToDateTime(TimeOnly.MaxValue);

        // Build base query
        var baseQuery = _purchaseOrderRepository.GetAsQueryable(
            filter: po => po.OrderDate >= fromDateTime && po.OrderDate <= toDateTime);

        if (!string.IsNullOrEmpty(request.BranchId))
        {
            baseQuery = baseQuery.Where(po => po.BranchId == request.BranchId);
        }

        // Get the data first, then aggregate in memory
        List<PurchaseOrder> purchaseOrders;

        if (!string.IsNullOrEmpty(request.ProductId))
        {
            // For product-specific report, include details and filter
            purchaseOrders = await baseQuery
                .Include(po => po.PurchaseOrderDetails)
                .Where(po => po.PurchaseOrderDetails.Any(d => d.ProductId == request.ProductId))
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }
        else
        {
            // For all products report
            purchaseOrders = await baseQuery
                .Include(po => po.PurchaseOrderDetails)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        // Calculate aggregates in memory
        decimal totalPurchaseAmount = 0;
        int totalPurchaseOrders = 0;
        int totalItemsPurchased = 0;

        if (!string.IsNullOrEmpty(request.ProductId))
        {
            // Product-specific aggregation
            foreach (var order in purchaseOrders)
            {
                var filteredDetails = order.PurchaseOrderDetails
                    .Where(d => d.ProductId == request.ProductId)
                    .ToList();

                if (filteredDetails.Any())
                {
                    totalPurchaseOrders++;
                    totalPurchaseAmount += filteredDetails.Sum(d => d.TotalPrice ?? 0);
                    totalItemsPurchased += filteredDetails.Sum(d => d.Quantity);
                }
            }
        }
        else
        {
            // All products aggregation
            totalPurchaseOrders = purchaseOrders.Count;
            totalPurchaseAmount = purchaseOrders.Sum(po => po.TotalAmount);
            totalItemsPurchased = purchaseOrders.Sum(po => po.PurchaseOrderDetails.Sum(d => d.Quantity));
        }

        // Get branch and product names
        string branchName = "All Branches";
        if (!string.IsNullOrEmpty(request.BranchId))
        {
            var branch = await _branchRepository.FindAsync(request.BranchId);
            branchName = branch?.BranchName ?? request.BranchId;
        }

        string productName = "All Products";
        if (!string.IsNullOrEmpty(request.ProductId))
        {
            var product = await _productRepository.FindAsync(request.ProductId);
            productName = product?.ProductName ?? request.ProductId;
        }

        return new Dictionary<string, string>
    {
        { "FromDate", request.FromDate.ToString("dd/MM/yyyy") },
        { "ToDate", request.ToDate.ToString("dd/MM/yyyy") },
        { "BranchName", branchName },
        { "ProductName", productName },
        { "TotalPurchaseAmount", totalPurchaseAmount.ToString("N2") },
        { "TotalPurchaseOrders", totalPurchaseOrders.ToString() },
        { "TotalItemsPurchased", totalItemsPurchased.ToString() },
        { "GeneratedDate", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") },
        { "ReportTitle", !string.IsNullOrEmpty(request.ProductId)
            ? $"{productName} Wise Purchase Report ({request.FromDate:dd/MM/yyyy} - {request.ToDate:dd/MM/yyyy})"
            : $"Product Wise Purchase Report ({request.FromDate:dd/MM/yyyy} - {request.ToDate:dd/MM/yyyy})" }
    };
    }

}