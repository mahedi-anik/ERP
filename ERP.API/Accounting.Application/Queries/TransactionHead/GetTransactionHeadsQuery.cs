using Accounting.Application.DTOs.Responses;
using Base.Application.DTOs.Requests;

namespace Accounting.Application.Queries.TransactionHead;

public class GetTransactionHeadsQuery : PagedQueryRequestBase<TransactionHeadResponse>
{
    public string SearchTerm { get; set; } = string.Empty;
}
