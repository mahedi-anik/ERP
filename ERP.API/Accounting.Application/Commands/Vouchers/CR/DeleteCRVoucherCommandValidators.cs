using FluentValidation;

namespace Accounting.Application.Commands.Vouchers.CR;

public class DeleteCRVoucherCommandValidators : AbstractValidator<DeleteCRVoucherCommand>
{
    public DeleteCRVoucherCommandValidators()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required.");
    }
}
