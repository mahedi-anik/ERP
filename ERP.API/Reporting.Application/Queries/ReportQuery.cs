using Base.Application.DTOs.Responses;
using MediatR;
using Reporting.Application.DTOs.Responses;
using static Reporting.Domain.Enums.Enums;

namespace Reporting.Application.Queries;

public class ReportQuery : IRequest<QueryRecordResponse<FileResponse>>
{
    public string ReportName { get; set; } = string.Empty;

    public ReportType ReportType { get; set; } = ReportType.PDF;

    public string? lang { get; set; }
}
