using Base.Application.DTOs.Responses;
using MediatR;

namespace Accounting.Application.Commands.AccountsHeadTypes;

public class UpdateAccountsHeadTypeCommand : IRequest<ServiceResponse>
{
    public string Id { get; set; }
    public int? SequenceId { get; set; }
    public string? AccountHeadTypeName { get; set; }
    public bool IsActive { get; set; }
}
