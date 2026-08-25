using Accounting.Application.DTOs.Responses;
using Base.Application.DTOs.Responses;
using MediatR;

namespace Accounting.Application.Queries.AccountsSubHeadTypes;

public class GetAccountsSubHeadTypeQuery
    : IRequest<QueryRecordResponse<AccountSubHeadTypesResponse>>
{
    public string Id { get; set; }
}
