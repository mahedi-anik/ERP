using Accounting.Application.Repositories.Interfaces;
using FluentValidation;

namespace Accounting.Application.Queries.FinancialYear;

public class GetFinancialYearQueryValidator(IFinancialYearRepository financialYearRepository)
    : AbstractValidator<GetFinancialYearQuery>
{
    private readonly IFinancialYearRepository _financialYearRepository = financialYearRepository;
}
