using Accounting.Application.DTOs.Responses;
using Base.Application.DTOs.Responses;
using MediatR;

namespace Accounting.Application.Queries.FinancialYear;

public class GetFinancialYearQuery : IRequest<QueryRecordResponse<FinancialYearResponse>>
{
    public string Id { get; set; }
}
