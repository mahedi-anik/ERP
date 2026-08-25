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

namespace Reporting.Application.Queries.SalesQueries;

public class GetSalesOrderReportHandler(
    ILogger<GetSalesOrderReportHandler> logger,
    GetSalesOrderReportValidator validator,
    IAuthenticationContextProvider authenticationContext,
    IReportService reportService,
    ISalesOrderRepository salesOrderRepository
) : IRequestHandler<GetSalesOrderReportQuery, QueryRecordResponse<FileResponse>>
{
    private readonly ILogger<GetSalesOrderReportHandler> _logger = logger;
    private readonly GetSalesOrderReportValidator _validator = validator;
    private readonly IReportService _reportService = reportService;
    private readonly IAuthenticationContextProvider _authenticationContextProvider = authenticationContext;
    private readonly ISalesOrderRepository _salesOrderRepository = salesOrderRepository;

    public async Task<QueryRecordResponse<FileResponse>> Handle(
        GetSalesOrderReportQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = _authenticationContextProvider.GetAuthenticationContext();

            var salesOrder = await _salesOrderRepository.FindAsync(
                request.SalesOrderId,
                includes: query => query
                    .Include(po => po.SalesOrderDetails!)
                        .ThenInclude(d => d.Product)
                    .Include(po => po.Customer)
                    .Include(po => po.Branch)
                    .Include(po => po.Employee)
            );

            if (salesOrder == null)
            {
                throw new InvalidOperationException($"Sales Order with ID '{request.SalesOrderId}' not found.");
            }

            var dataSources = PrepareDataSources(salesOrder);
            var reportParameters = PrepareReportParameters(salesOrder);

            var reportFileByte = _reportService.GenerateReportAsync(
                new(
                    ReportName: ReportConstant.SalesOrderReport,
                    ReportType: request.ReportType,
                    lang: null,
                    ReportParameters: reportParameters,
                    DataSources: dataSources
                ));

            var fileResponse = new FileResponse
            {
                ReportName = ReportNameBuilderUtility.GetReportName(
                    $"SalesOrder_{salesOrder.InvoiceNo}",
                    request.ReportType),
                ReportType = request.ReportType.ToString(),
                Bytes = reportFileByte
            };

            return QueryRecordResponse<FileResponse>.BuildSuccessResponse(
                fileResponse, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating Sales Order Report for ID: {SalesOrderId}", request.SalesOrderId);
            return QueryRecordResponse<FileResponse>.BuildErrorResponse(
                ex.Message, _authenticationContextProvider.GetAuthenticationContext().RequestUri);
        }
    }

    private Dictionary<string, DataTable> PrepareDataSources(SalesOrder salesOrder)
    {
        var detailResponses = new List<SalesOrderDetailResponse>();

        foreach (var detail in salesOrder.SalesOrderDetails ?? Enumerable.Empty<SalesOrderDetail>())
        {
            detailResponses.Add(new SalesOrderDetailResponse
            {
                OrderDate = salesOrder.OrderDate,
                InvoiceNo = salesOrder.InvoiceNo ?? "N/A",
                CustomerName = salesOrder.Customer?.CustomerName ?? "N/A",
                BranchName = salesOrder.Branch?.BranchName ?? "N/A",
                ProductCode = detail.Product?.Code ?? "N/A",
                ProductName = detail.Product?.ProductName ?? "N/A",
                SalesmanName = salesOrder.Employee?.EmployeeName ?? "N/A",
                Quantity = detail.Quantity,
                UnitPrice = detail.UnitPrice,
                TotalPrice = detail.TotalPrice,
                UnitVAT = detail.UnitVAT ?? 0m,
                TotalVAT = detail.TotalVAT,
                Discount = detail.Discount,
                TotalDiscount = salesOrder.TotalDiscount
            });
        }

        var detailsDataTable = detailResponses.Any()
            ? DataTableUtility.ToDataTable(detailResponses)
            : new DataTable("SalesOrder");

        return new Dictionary<string, DataTable>
        {
            { "SalesOrder", detailsDataTable }
        };
    }

    private Dictionary<string, string> PrepareReportParameters(SalesOrder salesOrder)
    {
        return new Dictionary<string, string>
        {
            { "ReportTitle", $"Sales Order Report - {salesOrder.InvoiceNo}" },
            { "OrderDate", salesOrder.OrderDate.ToString("dd/MM/yyyy") },
            { "InvoiceNo", salesOrder.InvoiceNo ?? "N/A" },
            { "TotalAmount", salesOrder.TotalAmount.ToString("F2", CultureInfo.InvariantCulture) },
            { "TotalDiscount", salesOrder.TotalDiscount.ToString("F2", CultureInfo.InvariantCulture) },
            { "GeneratedDate", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }
        };
    }
}