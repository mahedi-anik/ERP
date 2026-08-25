using Accounting.Application.DTOs.Requests;
using FluentValidation;

namespace Accounting.Application.Validators;

public class VoucherItemRequestValidator : AbstractValidator<VoucherItemRequest>
{
    public VoucherItemRequestValidator()
    {
        RuleFor(x => x.TransactionHeadId)
            .NotEmpty()
            .WithMessage("Transaction Head cannot be empty.");

        RuleFor(x => x.CRAmount)
            .GreaterThan(0)
            .WithMessage("CRAmount must be greater than 0.")
            .When(x => x.DRAmount == 0);

        RuleFor(x => x.DRAmount)
            .GreaterThan(0)
            .WithMessage("DRAmount must be greater than 0.")
            .When(x => x.CRAmount == 0);
    }
}
