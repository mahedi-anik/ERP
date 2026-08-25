using Accounting.Application.DTOs.Responses;
using Base.Application.DTOs.Responses;
using MediatR;

namespace Accounting.Application.Queries.AccountsHeadTypes;

public class GetAccountsHeadTypeQuery : IRequest<QueryRecordResponse<AccountHeadTypesResponse>>
{
    public string Id { get; set; }
}
