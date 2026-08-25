using FluentValidation;

namespace InventoryManagement.Application.Commands.Transactions.Deposits.Bases;

public class DepositBaseCommandValidator : AbstractValidator<DepositBaseCommand>
{
    public DepositBaseCommandValidator()
    {
        RuleFor(x => x.DepositDate)
            .ExclusiveBetween(DateTime.MinValue, DateTime.Today.AddDays(1))
            .WithMessage($"{nameof(AddDepositCommand.DepositDate)} can't be future date.");

        RuleFor(x => x.Amount).GreaterThan(0);
    }
}
