using Base.Application.Repositories.Interfaces;
using FluentValidation;

namespace InventoryManagement.Application.Commands.Transactions.Deposits;

public class UpdateDepositCommandValidator : AbstractValidator<UpdateDepositCommand>
{
    private readonly IGenericRepository _genericRepository;

    public UpdateDepositCommandValidator(
        IValidator<AddDepositCommand> validator,
        IGenericRepository genericRepository
    )
    {
        _genericRepository = genericRepository;

        Include(validator);

        RuleFor(x => x.Id)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .MustAsync(BeAnExistingDeposit)
            .WithMessage($"Must be an existing {nameof(Deposit)}");
    }

    private async Task<bool> BeAnExistingDeposit(string depositId, CancellationToken token)
    {
        return await _genericRepository.ExistAsync<Deposit>(id: depositId);
    }
}
