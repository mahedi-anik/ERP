using Accounting.Application.DTOs.Requests;
using FluentValidation;

namespace Accounting.Application.Validators;

public class TransactionRequestValidator : AbstractValidator<TransactionRequest>
{
    public TransactionRequestValidator()
    {
        RuleFor(x => x.CR)
            .NotEmpty()
            .WithMessage("CR cannot be empty.")
            .GreaterThan(0)
            .WithMessage("CR amount must be greater than 0.")
            .When(x => x.VoucherType == Base.Domain.Enums.VoucherType.CR);

        RuleFor(x => x.DR).NotEmpty().WithMessage("DR cannot be empty.");

        RuleFor(x => x.TransactionHeadId)
            .NotEmpty()
            .WithMessage("Transaction Head cannot be empty.");

        RuleFor(x => x.PaymentTypeId).NotEmpty().WithMessage("Payment Type cannot be empty.");
    }
}
