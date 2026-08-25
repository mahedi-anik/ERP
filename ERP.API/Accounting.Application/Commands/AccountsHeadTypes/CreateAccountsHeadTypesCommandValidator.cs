using Accounting.Application.Repositories.Interfaces;
using FluentValidation;

namespace Accounting.Application.Commands.AccountsHeadTypes;

public class CreateAccountsHeadTypesCommandValidator
    : AbstractValidator<CreateAccountsHeadTypesCommand>
{
    private readonly IAccountHeadTypesRepository _repository;

    public CreateAccountsHeadTypesCommandValidator(IAccountHeadTypesRepository repository)
    {
        _repository = repository;
        RuleFor(x => x.AccountHeadTypeName).NotNull().NotEmpty();
        RuleFor(x => x.AccountHeadTypeName)
            .MustAsync(NotBeAnExistingAccountHeadTypeName)
            .WithMessage("Account HeadType already in use");
        RuleFor(x => x.SequenceId)
            .NotNull()
            .NotEmpty()
            .MustAsync(NotBeAnExistingSequenceId)
            .WithMessage("Id already exists");
    }

    private async Task<bool> NotBeAnExistingAccountHeadTypeName(
        string accountHeadTypeName,
        CancellationToken token
    )
    {
        return !await _repository.BeAnExistingAccountHeadTypes(accountHeadTypeName);
    }

    private async Task<bool> NotBeAnExistingSequenceId(
        int? sequenceId,
        CancellationToken cancellationToken
    )
    {
        return !await _repository.IsSequenceIdExisting(sequenceId);
    }
}
