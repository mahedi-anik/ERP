using Accounting.Application.DTOs.Responses;
using Base.Application.DTOs.Requests;

namespace Accounting.Application.Queries.AccountsSubHeadTypes;

public class GetAccountSubHeadTypesByAccountsHeadQuery
    : QueryRequestBase<AccountSubHeadTypesResponse>
{
    public string AccountHeadTypeId { get; set; }
}
