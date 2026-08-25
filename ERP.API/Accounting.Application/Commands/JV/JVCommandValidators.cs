using Accounting.Application.Repositories.Interfaces;
using Accounting.Application.Validators;
using FluentValidation;

namespace Accounting.Application.Commands.JV;

public partial class JVCommandValidators : AbstractValidator<JVCommand>
{
    private readonly IJVRepository _repository;

    public JVCommandValidators(IJVRepository repository)
    {
        _repository = repository;

        RuleFor(x => x.TransactionResponses)
            .NotEmpty()
            .WithMessage("Transactions list cannot be empty.");

        RuleForEach(x => x.TransactionResponses).SetValidator(new TransactionsValidator());
    }
}
