using Accounting.Application.DTOs.Requests;
using Base.Application.DTOs.Responses;
using MediatR;

namespace Accounting.Application.Queries.DR;

public class GetDRQuery : IRequest<QueryRecordsResponse<TransactionRequest>>
{
    public string VoucherNo { get; set; } = string.Empty;
}
