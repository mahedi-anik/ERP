using Base.Application.DTOs.Responses;
using MediatR;
using Reporting.Application.DTOs.Responses;
using static Reporting.Domain.Enums.Enums;

namespace Reporting.Application.Queries.AvailableStockQueries;

public class GetLowStockAlertReportQuery : IRequest<QueryRecordResponse<FileResponse>>
{
    public string BranchId { get; set; } = string.Empty;
    public string? WarehouseId { get; set; }
    public int MinimumStockThreshold { get; set; } = 10; // Default threshold
    public ReportType ReportType { get; set; } = ReportType.PDF;
}
