using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Accounting;
using FluentValidation;

namespace Accounting.Application.Commands.Vouchers.CR;

public partial class UpdateCRVoucherCommandValidators : AbstractValidator<UpdateCRVoucherCommand>
{
    private readonly IGenericRepository _genericRepository;

    public UpdateCRVoucherCommandValidators(
        IGenericRepository genericRepository,
        IValidator<AddCRVoucherCommand> addVoucherCommandValidator
    )
    {
        _genericRepository = genericRepository;

        Include(addVoucherCommandValidator);

        RuleFor(x => x.Id)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .MustAsync(BeAnExistingVoucher)
            .WithMessage("Voucher doesn't exist.");
    }

    private async Task<bool> BeAnExistingVoucher(string id, CancellationToken arg2)
    {
        return await _genericRepository.ExistAsync<Voucher>(id);
    }
}
