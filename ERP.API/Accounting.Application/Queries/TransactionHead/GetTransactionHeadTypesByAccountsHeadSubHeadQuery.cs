using Accounting.Application.DTOs.Responses;
using Base.Application.DTOs.Requests;

namespace Accounting.Application.Queries.TransactionHead;

public class GetTransactionHeadTypesByAccountsHeadSubHeadQuery
    : QueryRequestBase<TransactionHeadResponse>
{
    public string AccountHeadTypeId { get; set; }
    public string? AccountSubHeadTypeId { get; set; }
}
