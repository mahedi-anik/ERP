using FluentValidation;

namespace InventoryManagement.Application.Queries.SalesOrders;

public class GetSalesOrdersQueryValidator : AbstractValidator<GetSalesOrdersQuery>
{

    public GetSalesOrdersQueryValidator()
    {
        RuleFor(x => x.PageIndex).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PageSize).GreaterThan(0);
    }

}
