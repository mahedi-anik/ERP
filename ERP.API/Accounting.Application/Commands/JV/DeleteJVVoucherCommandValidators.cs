using FluentValidation;

namespace Accounting.Application.Commands.JV;

public class DeleteJVVoucherCommandValidators : AbstractValidator<DeleteJVVoucherCommand>
{
    public DeleteJVVoucherCommandValidators()
    {
        RuleFor(x => x.VoucherNo).NotEmpty().WithMessage("VoucherNo is required.");
    }
}
