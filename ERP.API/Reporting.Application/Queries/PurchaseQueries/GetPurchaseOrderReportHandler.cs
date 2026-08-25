using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Utilities;
using Base.Domain.Entities.InventoryManagement;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Reporting.Application.Constants;
using Reporting.Application.DTOs.Responses;
using Reporting.Application.Services.Interface;
using Reporting.Application.Utility;
using System.Data;
using System.Globalization;

namespace Reporting.Application.Queries.PurchaseQueries;

public class GetPurchaseOrderReportHandler(
    ILogger<GetPurchaseOrderReportHandler> logger,
    GetPurchaseOrderReportValidator validator,
    IAuthenticationContextProvider authenticationContext,
    IReportService reportService,
    IPurchaseOrderRepository purchaseOrderRepository
) : IRequestHandler<GetPurchaseOrderReportQuery, QueryRecordResponse<FileResponse>>
{
    private readonly ILogger<GetPurchaseOrderReportHandler> _logger = logger;
    private readonly GetPurchaseOrderReportValidator _validator = validator;
    private readonly IReportService _reportService = reportService;
    private readonly IAuthenticationContextProvider _authenticationContextProvider = authenticationContext;
    private readonly IPurchaseOrderRepository _purchaseOrderRepository = purchaseOrderRepository;

    public async Task<QueryRecordResponse<FileResponse>> Handle(
        GetPurchaseOrderReportQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = _authenticationContextProvider.GetAuthenticationContext();

            var purchaseOrder = await _purchaseOrderRepository.FindAsync(
                request.PurchaseOrderId,
                includes: query => query
                    .Include(po => po.PurchaseOrderDetails!)
                        .ThenInclude(d => d.Product)
                    .Include(po => po.Supplier)
                    .Include(po => po.Branch)
                    .Include(po => po.Warehouse)
            );

            if (purchaseOrder == null)
            {
                throw new InvalidOperationException($"Purchase Order with ID '{request.PurchaseOrderId}' not found.");
            }

            var dataSources = PrepareDataSources(purchaseOrder);
            var reportParameters = PrepareReportParameters(purchaseOrder);

            var reportFileByte = _reportService.GenerateReportAsync(
                new(
                    ReportName: ReportConstant.PurchaseOrderReport,
                    ReportType: request.ReportType,
                    lang: null,
                    ReportParameters: reportParameters,
                    DataSources: dataSources
                ));

            var fileResponse = new FileResponse
            {
                ReportName = ReportNameBuilderUtility.GetReportName(
                    $"PurchaseOrder_{purchaseOrder.ChallanNo}",
                    request.ReportType),
                ReportType = request.ReportType.ToString(),
                Bytes = reportFileByte
            };

            return QueryRecordResponse<FileResponse>.BuildSuccessResponse(
                fileResponse, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating Purchase Order Report for ID: {PurchaseOrderId}", request.PurchaseOrderId);
            return QueryRecordResponse<FileResponse>.BuildErrorResponse(
                ex.Message, _authenticationContextProvider.GetAuthenticationContext().RequestUri);
        }
    }

    private Dictionary<string, DataTable> PrepareDataSources(PurchaseOrder purchaseOrder)
    {
        var detailResponses = new List<PurchaseOrderDetailResponse>();

        foreach (var detail in purchaseOrder.PurchaseOrderDetails ?? Enumerable.Empty<PurchaseOrderDetail>())
        {
            detailResponses.Add(new PurchaseOrderDetailResponse
            {
                OrderDate = purchaseOrder.OrderDate,
                ChallanNo = purchaseOrder.ChallanNo ?? "N/A",
                SupplierInvoiceNo = purchaseOrder.SupplierInvoiceNo ?? "N/A",
                SupplierName = purchaseOrder.Supplier?.SupplierName ?? "N/A",
                BranchName = purchaseOrder.Branch?.BranchName ?? "N/A",
                WarehouseName = purchaseOrder.Warehouse?.WarehouseName ?? "N/A",
                ProductCode = detail.Product?.Code ?? "N/A",
                ProductName = detail.Product?.ProductName ?? "N/A",
                Quantity = detail.Quantity,
                UnitPrice = detail.UnitPrice ?? 0m,
                TotalPrice = detail.TotalPrice ?? 0m,
                UnitVAT = detail.UnitVAT ?? 0m,
                TotalVAT = detail.TotalVAT ?? 0m,
                PurchaseType = purchaseOrder.PurchaseType ?? "N/A",
                LCNo = purchaseOrder.LCNo ?? "N/A"
            });
        }

        var detailsDataTable = detailResponses.Any()
            ? DataTableUtility.ToDataTable(detailResponses)
            : new DataTable("PurchaseOrder");

        return new Dictionary<string, DataTable>
        {
            { "PurchaseOrders", detailsDataTable }
        };
    }

    private Dictionary<string, string> PrepareReportParameters(PurchaseOrder purchaseOrder)
    {
        return new Dictionary<string, string>
        {
            { "ReportTitle", $"Purchase Order Report - {purchaseOrder.ChallanNo}" },
            { "PurchaseOrderId", purchaseOrder.Id?.ToString() ?? "N/A" },
            { "OrderDate", purchaseOrder.OrderDate.ToString("dd/MM/yyyy") },
            { "ChallanNo", purchaseOrder.ChallanNo ?? "N/A" },
            { "TotalAmount", purchaseOrder.TotalAmount.ToString("F2", CultureInfo.InvariantCulture) },
            { "GeneratedDate", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }
        };
    }
}