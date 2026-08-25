using Accounting.Application.Repositories.Interfaces;
using Accounting.Application.Validators;
using FluentValidation;

namespace Accounting.Application.Commands.DR;

public partial class DRCommandValidators : AbstractValidator<DRCommand>
{
    private readonly IDRRepository _repository;

    public DRCommandValidators(IDRRepository repository)
    {
        _repository = repository;
        RuleFor(x => x.TransactionResponses)
            .NotEmpty()
            .WithMessage("Transactions list cannot be empty.");
        RuleForEach(x => x.TransactionResponses).SetValidator(new TransactionsValidator());
    }
}
