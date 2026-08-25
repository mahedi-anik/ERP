using FluentValidation;

namespace InventoryManagement.Application.Queries.Customers;

public class GetCustomersQueryValidator : AbstractValidator<GetCustomersQuery>
{

    public GetCustomersQueryValidator()
    {
        RuleFor(x => x.PageIndex).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PageSize).GreaterThan(0);
    }

}
