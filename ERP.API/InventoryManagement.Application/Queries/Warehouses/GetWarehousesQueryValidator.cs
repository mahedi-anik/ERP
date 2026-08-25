using FluentValidation;

namespace InventoryManagement.Application.Queries.Warehouses;

public class GetWarehousesQueryValidator : AbstractValidator<GetWarehousesQuery>
{

    public GetWarehousesQueryValidator()
    {
        RuleFor(x => x.PageIndex).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PageSize).GreaterThan(0);
    }

}
