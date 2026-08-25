using Accounting.Application.Repositories.Interfaces;
using FluentValidation;

namespace Accounting.Application.Commands.AccountsSubHeadTypes;

public class CreateAccountsSubHeadTypesValidator
    : AbstractValidator<CreateAccountsSubHeadTypesCommand>
{
    private readonly IAccountSubHeadTypesRepository _repository;

    public CreateAccountsSubHeadTypesValidator(IAccountSubHeadTypesRepository repository)
    {
        _repository = repository;
        RuleFor(x => x.AccountSubHeadTypeName).NotNull().NotEmpty();
        RuleFor(x => x)
            .MustAsync(NotBeAnExistingSubAccountHeadTypeName)
            .WithMessage("Account Sub HeadType already in use");
    }

    private async Task<bool> NotBeAnExistingSubAccountHeadTypeName(
        CreateAccountsSubHeadTypesCommand command,
        CancellationToken token
    )
    {
        return !await _repository.BeAnExistingAccountSubHeadTypes(
            command.AccountHeadTypeId,
            command.AccountSubHeadTypeName
        );
    }
}
