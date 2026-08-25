using Accounting.Application.DTOs.Requests;
using FluentValidation;

namespace Accounting.Application.Validators;

public class TransactionsValidator : AbstractValidator<TransactionRequest>
{
    public TransactionsValidator()
    {
        RuleFor(x => x.CR).NotEmpty().WithMessage("CR cannot be empty.");
        RuleFor(x => x.DR).NotEmpty().WithMessage("DR cannot be empty.");
        RuleFor(x => x.TransactionHeadId)
            .NotEmpty()
            .WithMessage("Transaction Head cannot be empty.");
        RuleFor(x => x.PaymentTypeId).NotEmpty().WithMessage("Payment Type cannot be empty.");
    }
}
