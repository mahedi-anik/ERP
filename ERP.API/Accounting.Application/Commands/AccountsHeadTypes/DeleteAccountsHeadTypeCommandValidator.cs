using FluentValidation;

namespace Accounting.Application.Commands.AccountsHeadTypes;

public class DeleteAccountsHeadTypeCommandValidator : AbstractValidator<DeleteAccountsHeadTypeCommand>
{
    public DeleteAccountsHeadTypeCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required.");
    }
}
