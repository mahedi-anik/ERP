using Accounting.Application.Repositories.Interfaces;
using FluentValidation;

namespace Accounting.Application.Commands.FinancialYear;

public class UpdateFinancialYearCommandValidator : AbstractValidator<UpdateFinancialYearCommand>
{
    private readonly IFinancialYearRepository _financialYearRepository;

    public UpdateFinancialYearCommandValidator(IFinancialYearRepository financialYearRepository)
    {
        _financialYearRepository = financialYearRepository;

        RuleFor(X => X.Id).NotNull().NotEmpty();

        RuleFor(x => x.FinancialYearName).NotNull().NotEmpty();
    }
}
