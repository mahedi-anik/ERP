using FluentValidation;

namespace Accounting.Application.Queries.AccountsHeadTypes;

public class GetAccountsHeadTypesValidators : AbstractValidator<GetAccountsHeadTypesQuery>
{
    public GetAccountsHeadTypesValidators()
    {
        RuleFor(x => x.PageIndex).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PageSize).GreaterThan(0);
    }
}
