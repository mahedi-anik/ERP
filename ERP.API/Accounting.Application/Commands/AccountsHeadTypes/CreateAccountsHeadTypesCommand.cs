using Base.Application.DTOs.Responses;
using MediatR;

namespace Accounting.Application.Commands.AccountsHeadTypes;

public class CreateAccountsHeadTypesCommand : IRequest<ServiceResponse>
{
    public int? SequenceId { get; set; }
    public string? AccountHeadTypeName { get; set; }
    public bool IsActive { get; set; }
}
