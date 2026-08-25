using Accounting.Application.DTOs.Requests;
using Base.Application.DTOs.Requests;

namespace Accounting.Application.Queries.JV;

public class GetJVsQuery : PagedQueryRequestBase<TransactionRequest>
{
    public string SearchTerm { get; set; } = string.Empty;
}
