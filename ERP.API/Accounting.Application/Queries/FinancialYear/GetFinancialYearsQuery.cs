using Accounting.Application.DTOs.Responses;
using Base.Application.DTOs.Requests;

namespace Accounting.Application.Queries.FinancialYear;

public class GetFinancialYearsQuery : PagedQueryRequestBase<FinancialYearResponse>
{
    public string SearchTerm { get; set; } = string.Empty;
}
