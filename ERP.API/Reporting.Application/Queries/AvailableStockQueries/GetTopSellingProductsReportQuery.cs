using Base.Application.DTOs.Responses;
using MediatR;
using Reporting.Application.DTOs.Responses;
using static Reporting.Domain.Enums.Enums;

namespace Reporting.Application.Queries.AvailableStockQueries;

public class GetTopSellingProductsReportQuery : IRequest<QueryRecordResponse<FileResponse>>
{
    public string BranchId { get; set; } = string.Empty;
    public string? WarehouseId { get; set; }
    public DateOnly FromDate { get; set; }
    public DateOnly ToDate { get; set; }
    public int TopCount { get; set; } = 10;
    public ReportType ReportType { get; set; } = ReportType.PDF;
}
