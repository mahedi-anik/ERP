using Accounting.Application.Repositories.Interfaces;
using FluentValidation;

namespace Accounting.Application.Commands.FinancialYear;

public class CreateFinancialYearCommandValidator : AbstractValidator<CreateFinancialYearCommand>
{
    private readonly IFinancialYearRepository _financialYearRepository;

    public CreateFinancialYearCommandValidator(IFinancialYearRepository financialYearRepository)
    {
        _financialYearRepository = financialYearRepository;
        RuleFor(x => x.FinancialYearName).NotNull().NotEmpty();
        RuleFor(x => x)
            .MustAsync(NotBeAnFinancialYear)
            .WithMessage("Financial Year already in use");
        RuleFor(x => x.SequenceId)
            .NotNull()
            .NotEmpty()
            .MustAsync(NotBeAnExistingSequenceId)
            .WithMessage("Id already exists");
    }

    private async Task<bool> NotBeAnFinancialYear(
        CreateFinancialYearCommand command,
        CancellationToken token
    )
    {
        DateTime startDate = command.StartDate ?? DateTime.MinValue;
        DateTime endDate = command.EndDate ?? DateTime.MinValue;
        return !await _financialYearRepository.BeAnExistingFinancialYear(
            command.FinancialYearName,
            startDate,
            endDate
        );
    }

    private async Task<bool> NotBeAnExistingSequenceId(
        int? sequenceId,
        CancellationToken cancellationToken
    )
    {
        return !await _financialYearRepository.IsSequenceIdExisting(sequenceId);
    }
}
