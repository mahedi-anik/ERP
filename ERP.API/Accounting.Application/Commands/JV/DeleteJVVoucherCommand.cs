using Base.Application.DTOs.Responses;
using MediatR;

namespace Accounting.Application.Commands.JV;

public class DeleteJVVoucherCommand : IRequest<ServiceResponse>
{
    public string VoucherNo { get; set; } = string.Empty;
}
