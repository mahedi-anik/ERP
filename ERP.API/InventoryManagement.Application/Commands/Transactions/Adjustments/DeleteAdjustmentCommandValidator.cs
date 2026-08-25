using Base.Application.Services.Interfaces;
using FluentValidation;

namespace InventoryManagement.Application.Commands.Transactions.Adjustments;

public class DeleteAdjustmentCommandValidator : AbstractValidator<DeleteAdjustmentCommand>
{
    public DeleteAdjustmentCommandValidator(
        IAccessPermissionValidationService accessPermissionValidationService
    )
    {
        RuleFor(x => x.Id)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .MustAsync(accessPermissionValidationService.MustHaveDeletePermission<Adjustment>)
            .WithMessage($"User doesn't have permission to delete Adjustment.");
    }
}
