using Base.Application.Repositories.Interfaces;
using FluentValidation;
using InventoryManagement.Application.DTOs.Requests;

namespace InventoryManagement.Application.Commands.Transactions.Deposits;

public class AddDepositCommandValidator : AbstractValidator<AddDepositCommand>
{
    private readonly IGenericRepository _genericRepository;

    public AddDepositCommandValidator(IGenericRepository genericRepository)
    {
        _genericRepository = genericRepository;

        RuleFor(x => x.DepositDate)
            .ExclusiveBetween(DateTime.MinValue, DateTime.Today.AddDays(1))
            .WithMessage($"{nameof(AddDepositCommand.DepositDate)} can't be future date.");

        RuleFor(x => x.Amount).GreaterThan(0);

        RuleFor(x => x.Items).NotNull().NotEmpty();

        RuleForEach(x => x.Items)
            .NotNull()
            .NotEmpty()
            .MustAsync(BeAnExistingAccount)
            .WithMessage($"{nameof(Account)} not exists.")
            .When(x => x.Items is not null && x.Items.Length > 0);

        RuleFor(x => x)
            .Must(MatchDepositAmountWithLineItemAmountSum)
            .WithMessage(
                $"{nameof(AddDepositCommand.Amount)} must match with Total LineItem Deposit amount."
            )
            .When(x => x.Items is not null && x.Items.Length > 0);
    }

    private async Task<bool> BeAnExistingAccount(DepositItemRequest item, CancellationToken token)
    {
        return await _genericRepository.ExistAsync<Account>(id: item.AccountId);
    }

    private static bool MatchDepositAmountWithLineItemAmountSum(AddDepositCommand command)
    {
        return command.Amount == command.Items.Sum(x => x.Amount);
    }
}
