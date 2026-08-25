using FluentValidation;

namespace Accounting.Application.Commands.DR;

public class DeleteDRVoucherCommandValidators : AbstractValidator<DeleteDRVoucherCommand>
{
    public DeleteDRVoucherCommandValidators()
    {
        RuleFor(x => x.VoucherNo).NotEmpty().WithMessage("VoucherNo is required.");
    }
}
