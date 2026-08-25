using Base.Application.DTOs.Responses;
using MediatR;
using Reporting.Application.DTOs.Responses;
using static Reporting.Domain.Enums.Enums;

namespace Reporting.Application.Queries.AvailableStockQueries;

public class GetWarehouseWiseAvailableStockReportQuery : IRequest<QueryRecordResponse<FileResponse>>
{
    public string BranchId { get; set; } = string.Empty;
    public string WarehouseId { get; set; } = string.Empty;
    public ReportType ReportType { get; set; } = ReportType.PDF;
}
