using FluentValidation;

namespace InventoryManagement.Application.Queries.Suppliers;

public class GetSuppliersQueryValidator : AbstractValidator<GetSuppliersQuery>
{

    public GetSuppliersQueryValidator()
    {
        RuleFor(x => x.PageIndex).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PageSize).GreaterThan(0);
    }

}
