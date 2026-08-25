using Accounting.Application.DTOs.Responses;
using Base.Application.DTOs.Responses;
using MediatR;

namespace Accounting.Application.Queries.CR;

public class GetCRQuery : IRequest<QueryRecordResponse<VoucherResponse>>
{
    public string Id { get; set; } = string.Empty;
}
