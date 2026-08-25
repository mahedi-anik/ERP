using Base.Application.DTOs.Responses;
using MediatR;
using Reporting.Application.DTOs.Responses;
using static Reporting.Domain.Enums.Enums;

namespace Reporting.Application.Queries.SalesQueries;

public class GetSalesOrderReportQuery : IRequest<QueryRecordResponse<FileResponse>>
{
    public string SalesOrderId { get; set; } = string.Empty;
    public ReportType ReportType { get; set; } = ReportType.PDF;
}
