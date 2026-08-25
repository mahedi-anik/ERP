using FluentValidation;

namespace InventoryManagement.Application.Queries.Transactions.Adjustments;

public class GetAdjustmentsQueryValidator : AbstractValidator<GetAdjustmentsQuery>
{
    public GetAdjustmentsQueryValidator()
    {
        RuleFor(x => x.PageIndex).GreaterThanOrEqualTo(0);

        RuleFor(x => x.PageSize).GreaterThan(0);
    }
}
