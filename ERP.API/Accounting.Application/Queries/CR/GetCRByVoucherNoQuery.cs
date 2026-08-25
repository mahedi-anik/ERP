using Accounting.Application.DTOs.Responses;
using Base.Application.DTOs.Responses;
using MediatR;

namespace Accounting.Application.Queries.CR;

public class GetCRByVoucherNoQuery : IRequest<QueryRecordResponse<VoucherResponse>>
{
    public string VoucherNo { get; set; } = string.Empty;
}
