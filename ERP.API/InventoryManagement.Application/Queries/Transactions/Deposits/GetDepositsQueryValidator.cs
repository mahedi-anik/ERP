using FluentValidation;

namespace InventoryManagement.Application.Queries.Transactions.Deposits;

public class GetDepositsQueryValidator : AbstractValidator<GetDepositsQuery>
{
    public GetDepositsQueryValidator()
    {
        RuleFor(x => x.PageIndex).GreaterThanOrEqualTo(0);

        RuleFor(x => x.PageSize).GreaterThan(0);
    }
}
