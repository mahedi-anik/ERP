using Base.Application.Services.Interfaces;
using FluentValidation;

namespace InventoryManagement.Application.Commands.Transactions.Deposits;

public class DeleteDepositCommandValidator : AbstractValidator<DeleteDepositCommand>
{
    public DeleteDepositCommandValidator(
        IAccessPermissionValidationService accessPermissionValidationService
    )
    {
        RuleFor(x => x.Id)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .MustAsync(accessPermissionValidationService.MustHaveDeletePermission<Deposit>)
            .WithMessage($"User doesn't have permission to delete Deposit.");
    }
}
