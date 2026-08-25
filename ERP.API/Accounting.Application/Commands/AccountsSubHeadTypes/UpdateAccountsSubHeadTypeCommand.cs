using Base.Application.DTOs.Responses;
using MediatR;

namespace Accounting.Application.Commands.AccountsSubHeadTypes;

public class UpdateAccountsSubHeadTypeCommand : IRequest<ServiceResponse>
{
    public string Id { get; set; }
    public string? AccountHeadTypeId { get; set; }
    public string? AccountSubHeadTypeName { get; set; }
    public bool IsActive { get; set; }
}
