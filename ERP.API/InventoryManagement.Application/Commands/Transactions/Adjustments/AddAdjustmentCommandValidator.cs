using Base.Application.Repositories.Interfaces;
using FluentValidation;
using InventoryManagement.Application.DTOs.Requests;

namespace InventoryManagement.Application.Commands.Transactions.Adjustments;

public class AddAdjustmentCommandValidator : AbstractValidator<AddAdjustmentCommand>
{
    private readonly IGenericRepository _genericRepository;

    public AddAdjustmentCommandValidator(IGenericRepository genericRepository)
    {
        _genericRepository = genericRepository;

        RuleFor(x => x.AdjustmentDate)
            .ExclusiveBetween(DateTime.MinValue, DateTime.Today.AddDays(1))
            .WithMessage($"{nameof(AddAdjustmentCommand.AdjustmentDate)} can't be future date.");

        RuleFor(x => x.Items).NotNull().NotEmpty();

        RuleForEach(x => x.Items)
            .NotNull()
            .NotEmpty()
            .MustAsync(BeAnExistingAccount)
            .WithMessage($"{nameof(Account)} not exists.")
            .When(x => x.Items is not null && x.Items.Length > 0);

        RuleFor(x => x)
            .Must(MatchAdjustmentAmountWithLineItemAmountSum)
            .WithMessage(
                $"{nameof(AddAdjustmentCommand.Amount)} must match with Total LineItem Adjustment amount."
            )
            .When(x => x.Items is not null && x.Items.Length > 0);
    }

    private async Task<bool> BeAnExistingAccount(
        AdjustmentItemRequest item,
        CancellationToken token
    )
    {
        return await _genericRepository.ExistAsync<Account>(id: item.AccountId);
    }

    private static bool MatchAdjustmentAmountWithLineItemAmountSum(AddAdjustmentCommand command)
    {
        return command.Amount == command.Items.Sum(x => x.Amount);
    }
}
