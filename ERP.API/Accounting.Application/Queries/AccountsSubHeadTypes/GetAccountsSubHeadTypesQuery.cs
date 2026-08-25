using Accounting.Application.DTOs.Responses;
using Base.Application.DTOs.Requests;

namespace Accounting.Application.Queries.AccountsSubHeadTypes;

public class GetAccountsSubHeadTypesQuery : PagedQueryRequestBase<AccountSubHeadTypesResponse>
{
    public string SearchTerm { get; set; } = string.Empty;
}
