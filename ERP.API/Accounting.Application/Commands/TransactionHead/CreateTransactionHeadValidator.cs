using Accounting.Application.Repositories.Interfaces;
using FluentValidation;

namespace Accounting.Application.Commands.TransactionHead;

public class CreateTransactionHeadValidator : AbstractValidator<CreateTransactionHeadCommand>
{
    private readonly ITransactionHeadRepository _repository;

    public CreateTransactionHeadValidator(ITransactionHeadRepository repository)
    {
        _repository = repository;
        RuleFor(x => x.TransactionHeadName).NotNull().NotEmpty();
        RuleFor(x => x)
            .MustAsync(NotBeAnExistingTransactionHeadName)
            .WithMessage("Transaction Head already in use");
        RuleFor(x => x.SequenceId)
            .NotNull()
            .NotEmpty()
            .MustAsync(NotBeAnExistingSequenceId)
            .WithMessage("Id already exists");
    }

    private async Task<bool> NotBeAnExistingTransactionHeadName(
        CreateTransactionHeadCommand command,
        CancellationToken token
    )
    {
        return !await _repository.BeAnExistingTransactionHead(
            command.AccountHeadTypeId,
            command.AccountSubHeadTypeId,
            command.TransactionHeadName
        );
    }

    private async Task<bool> NotBeAnExistingSequenceId(
        int? sequenceId,
        CancellationToken cancellationToken
    )
    {
        return !await _repository.IsSequenceIdExisting(sequenceId);
    }
}
