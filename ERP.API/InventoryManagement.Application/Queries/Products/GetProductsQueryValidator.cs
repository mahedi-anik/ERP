using FluentValidation;

namespace InventoryManagement.Application.Queries.Products;

public class GetProductsQueryValidator : AbstractValidator<GetProductsQuery>
{

    public GetProductsQueryValidator()
    {
        RuleFor(x => x.PageIndex).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PageSize).GreaterThan(0);
    }

}
