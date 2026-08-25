using Accounting.Application.Repositories.Interfaces;
using FluentValidation;

namespace Accounting.Application.Commands.AccountsSubHeadTypes;

public class UpdateAccountSubHeadTypeValidator(IAccountSubHeadTypesRepository repository)
    : AbstractValidator<UpdateAccountsSubHeadTypeCommand>
{
    private readonly IAccountSubHeadTypesRepository _repository = repository;
}
