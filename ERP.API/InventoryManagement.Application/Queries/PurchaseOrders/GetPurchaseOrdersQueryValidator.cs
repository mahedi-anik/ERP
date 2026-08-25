using FluentValidation;

namespace InventoryManagement.Application.Queries.PurchaseOrders;

public class GetPurchaseOrdersQueryValidator : AbstractValidator<GetPurchaseOrdersQuery>
{

    public GetPurchaseOrdersQueryValidator()
    {
        RuleFor(x => x.PageIndex).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PageSize).GreaterThan(0);
    }

}
