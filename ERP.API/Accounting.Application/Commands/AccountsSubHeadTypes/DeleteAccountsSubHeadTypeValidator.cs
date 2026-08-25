using FluentValidation;

namespace Accounting.Application.Commands.AccountsSubHeadTypes;

public class DeleteAccountsSubHeadTypeValidator : AbstractValidator<DeleteAccountsSubHeadTypeCommand>
{
    public DeleteAccountsSubHeadTypeValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required.");
    }
}
