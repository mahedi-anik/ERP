using Base.Application.DTOs.Responses;
using MediatR;

namespace Accounting.Application.Commands.Vouchers.CR;

public class DeleteCRVoucherCommand : IRequest<ServiceResponse>
{
    public string Id { get; set; } = string.Empty;
}
