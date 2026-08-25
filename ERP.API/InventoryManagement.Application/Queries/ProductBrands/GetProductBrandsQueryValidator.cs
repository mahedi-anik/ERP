using FluentValidation;

namespace InventoryManagement.Application.Queries.ProductBrands;

public class GetProductBrandsQueryValidator : AbstractValidator<GetProductBrandsQuery>
{

    public GetProductBrandsQueryValidator()
    {
        RuleFor(x => x.PageIndex).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PageSize).GreaterThan(0);
    }

}
