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

public class GetDateWiseProductPurchaseReportHandler(
    ILogger<GetDateWiseProductPurchaseReportHandler> logger,
    GetDateWiseProductPurchaseReportValidator validator,
    IAuthenticationContextProvider authenticationContext,
    IReportService reportService,
    IBaseRepository<PurchaseOrder> purchaseOrderRepository,
    IBaseRepository<PurchaseOrderDetail> purchaseOrderDetailRepository,
    IBaseRepository<Product> productRepository,
    IBaseRepository<Supplier> supplierRepository,
    IBaseRepository<Branch> branchRepository,
    IBaseRepository<Warehouse> warehouseRepository
) : IRequestHandler<GetDateWiseProductPurchaseReportQuery, QueryRecordResponse<FileResponse>>
{
    private readonly ILogger<GetDateWiseProductPurchaseReportHandler> _logger = logger;
    private readonly GetDateWiseProductPurchaseReportValidator _validator = validator;
    private readonly IReportService _reportService = reportService;
    private readonly IAuthenticationContextProvider _authenticationContextProvider = authenticationContext;

    private readonly IBaseRepository<PurchaseOrder> _purchaseOrderRepository = purchaseOrderRepository;
    private readonly IBaseRepository<PurchaseOrderDetail> _purchaseOrderDetailRepository = purchaseOrderDetailRepository;
    private readonly IBaseRepository<Product> _productRepository = productRepository;
    private readonly IBaseRepository<Supplier> _supplierRepository = supplierRepository;
    private readonly IBaseRepository<Branch> _branchRepository = branchRepository;
    private readonly IBaseRepository<Warehouse> _warehouseRepository = warehouseRepository;

    public async Task<QueryRecordResponse<FileResponse>> Handle(
        GetDateWiseProductPurchaseReportQuery request,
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
                    ReportName: ReportConstant.DateWiseProductPurchaseReport,
                    ReportType: request.ReportType,
                    lang: null,
                    ReportParameters: await GetReportParameters(request, cancellationToken),
                    DataSources: dataSources
                ));

            var fileResponse = new FileResponse
            {
                ReportName = ReportNameBuilderUtility.GetReportName(
                    $"DateWiseProductPurchaseReport_{request.FromDate:yyyyMMdd}_{request.ToDate:yyyyMMdd}",
                    request.ReportType),
                ReportType = request.ReportType.ToString(),
                Bytes = reportFileByte
            };

            return QueryRecordResponse<FileResponse>.BuildSuccessResponse(
                fileResponse, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating Date Wise Product Purchase Report");
            return QueryRecordResponse<FileResponse>.BuildErrorResponse(
                ex.Message, _authenticationContextProvider.GetAuthenticationContext().RequestUri);
        }
    }

    private async Task<Dictionary<string, DataTable>> PrepareDataSources(
        GetDateWiseProductPurchaseReportQuery request,
        CancellationToken cancellationToken)
    {
        var fromDateTime = request.FromDate.ToDateTime(TimeOnly.MinValue);
        var toDateTime = request.ToDate.ToDateTime(TimeOnly.MaxValue);

        // Build efficient query with eager loading
        var query = _purchaseOrderRepository.GetAsQueryable(
            filter: po => po.OrderDate >= fromDateTime && po.OrderDate <= toDateTime);

        if (!string.IsNullOrEmpty(request.BranchId))
        {
            query = query.Where(po => po.BranchId == request.BranchId);
        }

        // Eager load all related entities in one query
        var purchaseOrders = await query
            .Include(po => po.PurchaseOrderDetails)
                .ThenInclude(detail => detail.Product)
            .Include(po => po.Supplier)
            .Include(po => po.Branch)
            .Include(po => po.Warehouse)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var purchaseDetails = new List<PurchaseOrderDetailResponse>();

        foreach (var order in purchaseOrders)
        {
            foreach (var detail in order.PurchaseOrderDetails ?? Enumerable.Empty<PurchaseOrderDetail>())
            {
                purchaseDetails.Add(new PurchaseOrderDetailResponse
                {
                    OrderDate = order.OrderDate,
                    ChallanNo = order.ChallanNo ?? "N/A",
                    SupplierInvoiceNo = order.SupplierInvoiceNo ?? "N/A",
                    SupplierName = order.Supplier?.SupplierName ?? "N/A",
                    BranchName = order.Branch?.BranchName ?? "N/A",
                    WarehouseName = order.Warehouse?.WarehouseName ?? "N/A",
                    ProductCode = detail.Product?.Code ?? "N/A",
                    ProductName = detail.Product?.ProductName,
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
        GetDateWiseProductPurchaseReportQuery request,
        CancellationToken cancellationToken)
    {
        var fromDateTime = request.FromDate.ToDateTime(TimeOnly.MinValue);
        var toDateTime = request.ToDate.ToDateTime(TimeOnly.MaxValue);

        var query = _purchaseOrderRepository.GetAsQueryable(
            filter: po => po.OrderDate >= fromDateTime && po.OrderDate <= toDateTime);

        if (!string.IsNullOrEmpty(request.BranchId))
            query = query.Where(po => po.BranchId == request.BranchId);

        var filteredOrders = await query
            .Include(po => po.PurchaseOrderDetails)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var totalPurchaseAmount = filteredOrders.Sum(po => po.TotalAmount);
        var totalPurchaseOrders = filteredOrders.Count;

        var totalItemsPurchased = filteredOrders
            .SelectMany(po => po.PurchaseOrderDetails ?? Enumerable.Empty<PurchaseOrderDetail>())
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
            { "TotalPurchaseAmount", totalPurchaseAmount.ToString("N2") },
            { "TotalPurchaseOrders", totalPurchaseOrders.ToString() },
            { "TotalItemsPurchased", totalItemsPurchased.ToString() },
            { "GeneratedDate", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") },
            { "ReportTitle", $"Date Wise Product Purchase Report ({request.FromDate:dd/MM/yyyy} - {request.ToDate:dd/MM/yyyy})" }
        };
    }
}