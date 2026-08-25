using FluentValidation;

namespace Accounting.Application.Queries.FinancialYear;

public class GetFinancialYearsQueryValidator : AbstractValidator<GetFinancialYearsQuery>
{
    public GetFinancialYearsQueryValidator()
    {
        RuleFor(x => x.PageIndex).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PageSize).GreaterThan(0);
    }
}
