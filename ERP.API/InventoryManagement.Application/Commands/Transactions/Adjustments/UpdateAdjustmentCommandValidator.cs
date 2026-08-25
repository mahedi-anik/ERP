using Base.Application.Repositories.Interfaces;
using FluentValidation;

namespace InventoryManagement.Application.Commands.Transactions.Adjustments;

public class UpdateAdjustmentCommandValidator : AbstractValidator<UpdateAdjustmentCommand>
{
    private readonly IGenericRepository _genericRepository;

    public UpdateAdjustmentCommandValidator(
        IValidator<AddAdjustmentCommand> validator,
        IGenericRepository genericRepository
    )
    {
        _genericRepository = genericRepository;

        Include(validator);

        RuleFor(x => x.Id)
            .NotNull()
            .NotEmpty()
            .MustAsync(BeAnExistingAdjustment)
            .WithMessage($"Must be an existing {nameof(Adjustment)}");
    }

    private async Task<bool> BeAnExistingAdjustment(string adjustmentId, CancellationToken token)
    {
        return await _genericRepository.ExistAsync<Adjustment>(id: adjustmentId);
    }
}
