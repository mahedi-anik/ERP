using Base.Application.DTOs.Responses;
using MediatR;
using Reporting.Application.DTOs.Responses;
using static Reporting.Domain.Enums.Enums;

namespace Reporting.Application.Queries.PurchaseQueries;

public class GetSupplierDateWiseProductPurchaseReportQuery : IRequest<QueryRecordResponse<FileResponse>>
{
    public string BranchId { get; set; } = string.Empty;
    public string SupplierId { get; set; } = string.Empty;
    public DateOnly FromDate { get; set; }
    public DateOnly ToDate { get; set; }
    public ReportType ReportType { get; set; } = ReportType.PDF;
}