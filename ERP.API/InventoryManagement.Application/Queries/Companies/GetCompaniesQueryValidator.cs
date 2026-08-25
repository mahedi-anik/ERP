using FluentValidation;

namespace InventoryManagement.Application.Queries.Companies;

public class GetCompaniesQueryValidator : AbstractValidator<GetCompaniesQuery>
{

    public GetCompaniesQueryValidator()
    {
        RuleFor(x => x.PageIndex).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PageSize).GreaterThan(0);
    }

}
