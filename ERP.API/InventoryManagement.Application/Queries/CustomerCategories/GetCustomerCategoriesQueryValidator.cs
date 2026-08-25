using FluentValidation;

namespace InventoryManagement.Application.Queries.CustomerCategories;

public class GetCustomerCategoriesQueryValidator : AbstractValidator<GetCustomerCategoriesQuery>
{

    public GetCustomerCategoriesQueryValidator()
    {
        RuleFor(x => x.PageIndex).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PageSize).GreaterThan(0);
    }

}
