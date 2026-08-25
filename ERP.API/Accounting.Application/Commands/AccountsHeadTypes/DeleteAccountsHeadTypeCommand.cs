using Base.Application.DTOs.Responses;
using MediatR;

namespace Accounting.Application.Commands.AccountsHeadTypes;

public class DeleteAccountsHeadTypeCommand : IRequest<ServiceResponse>
{
    public string Id { get; set; } = string.Empty;
}
