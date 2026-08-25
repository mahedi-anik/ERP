using Accounting.Application.DTOs.Requests;
using Base.Application.DTOs.Responses;
using MediatR;

namespace Accounting.Application.Queries.JV;

public class GetJVQuery : IRequest<QueryRecordsResponse<TransactionRequest>>
{
    public string VoucherNo { get; set; } = string.Empty;
}
