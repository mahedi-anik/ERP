using Base.Application.DTOs.Responses;
using MediatR;
using Reporting.Application.DTOs.Responses;
using static Reporting.Domain.Enums.Enums;

namespace Reporting.Application.Queries.AvailableStockQueries;

public class GetPurchaseSalesComparisonReportQuery : IRequest<QueryRecordResponse<FileResponse>>
{
    public string BranchId { get; set; } = string.Empty;
    public string? WarehouseId { get; set; }
    public string? ProductId { get; set; }
    public string? CategoryId { get; set; }
    public DateOnly FromDate { get; set; }
    public DateOnly ToDate { get; set; }
    public ComparisonPeriod Period { get; set; } = ComparisonPeriod.Monthly; // Daily, Weekly, Monthly, Quarterly, Yearly
    public ReportType ReportType { get; set; } = ReportType.PDF;
}
