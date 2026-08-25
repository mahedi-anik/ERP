using Accounting.Application.DTOs.Requests;
using FluentValidation;

namespace Accounting.Application.Commands.Vouchers.CR;

public partial class AddCRVoucherCommandValidators : AbstractValidator<AddCRVoucherCommand>
{
    public AddCRVoucherCommandValidators(IValidator<VoucherItemRequest> voucherItemRequestValidator)
    {
        RuleFor(x => x.Items).NotEmpty().WithMessage("Transactions list cannot be empty.");

        RuleForEach(x => x.Items).SetValidator(voucherItemRequestValidator);

        //RuleFor(x => x.PaymentTypeId).NotEmpty().WithMessage("Payment Type cannot be empty.");
    }
}
