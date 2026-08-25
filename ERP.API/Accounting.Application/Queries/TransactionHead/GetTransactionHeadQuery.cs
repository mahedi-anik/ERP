using Accounting.Application.DTOs.Responses;
using Base.Application.DTOs.Responses;
using MediatR;

namespace Accounting.Application.Queries.TransactionHead;

public class GetTransactionHeadQuery : IRequest<QueryRecordResponse<TransactionHeadResponse>>
{
    public string Id { get; set; }
}
