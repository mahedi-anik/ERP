using Accounting.Application.Repositories.Interfaces;
using FluentValidation;

namespace Accounting.Application.Commands.AccountsHeadTypes;

public class UpdateAccountsHeadTypeCommandValidator(
    IAccountHeadTypesRepository accountHeadTypesRepository
) : AbstractValidator<UpdateAccountsHeadTypeCommand>
{
    private readonly IAccountHeadTypesRepository _accountHeadTypesRepository =
        accountHeadTypesRepository;
}
