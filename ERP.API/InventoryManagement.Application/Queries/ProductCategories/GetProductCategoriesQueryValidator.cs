using FluentValidation;

namespace InventoryManagement.Application.Queries.ProductCategories;

public class GetProductCategoriesQueryValidator : AbstractValidator<GetProductCategoriesQuery>
{

    public GetProductCategoriesQueryValidator()
    {
        RuleFor(x => x.PageIndex).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PageSize).GreaterThan(0);
    }

}
