using Accounting.Application.DTOs.Responses;
using Base.Application.DTOs.Requests;

namespace Accounting.Application.Queries.CR;

public class GetCRsQuery : PagedQueryRequestBase<VoucherResponse>
{
    public string SearchTerm { get; set; } = string.Empty;
}
