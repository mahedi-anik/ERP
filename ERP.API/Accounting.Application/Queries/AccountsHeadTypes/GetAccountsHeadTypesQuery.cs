using Accounting.Application.DTOs.Responses;
using Base.Application.DTOs.Requests;

namespace Accounting.Application.Queries.AccountsHeadTypes;

public class GetAccountsHeadTypesQuery : PagedQueryRequestBase<AccountHeadTypesResponse>
{
    public string SearchTerm { get; set; } = string.Empty;
}
