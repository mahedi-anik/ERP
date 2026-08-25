using Accounting.Application.DTOs.Requests;
using Base.Application.DTOs.Requests;

namespace Accounting.Application.Queries.DR;

public class GetDRsQuery : PagedQueryRequestBase<TransactionRequest>
{
    public string SearchTerm { get; set; } = string.Empty;
}
