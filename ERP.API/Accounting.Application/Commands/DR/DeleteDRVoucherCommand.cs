using Base.Application.DTOs.Responses;
using MediatR;

namespace Accounting.Application.Commands.DR;

public class DeleteDRVoucherCommand : IRequest<ServiceResponse>
{
    public string VoucherNo { get; set; } = string.Empty;
}
