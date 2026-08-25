using FluentValidation;

namespace Accounting.Application.Queries.AccountsSubHeadTypes;

public class GetAccountsSubHeadTypesQueryValidators : AbstractValidator<GetAccountsSubHeadTypesQuery>
{
    public GetAccountsSubHeadTypesQueryValidators()
    {
        RuleFor(x => x.PageIndex).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PageSize).GreaterThan(0);
    }
}
