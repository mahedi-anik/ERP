using Base.Application.DTOs.Responses;
using MediatR;

namespace Accounting.Application.Commands.AccountsSubHeadTypes;

public class DeleteAccountsSubHeadTypeCommand : IRequest<ServiceResponse>
{
    public string Id { get; set; } = string.Empty;
}
