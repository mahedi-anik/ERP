using Base.Application.DTOs.Responses;
using MediatR;
using Reporting.Application.DTOs.Responses;
using static Reporting.Domain.Enums.Enums;

namespace Reporting.Application.Queries.PurchaseQueries;

public class GetPurchaseOrderReportQuery : IRequest<QueryRecordResponse<FileResponse>>
{
    public string PurchaseOrderId { get; set; } = string.Empty;
    public ReportType ReportType { get; set; } = ReportType.PDF;
}
