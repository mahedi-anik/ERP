using FluentValidation;

namespace Accounting.Application.Commands.TransactionHead;

public class DeleteTransactionHeadValidator : AbstractValidator<DeleteTransactionHeadCommand>
{
    public DeleteTransactionHeadValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required.");
    }
}
