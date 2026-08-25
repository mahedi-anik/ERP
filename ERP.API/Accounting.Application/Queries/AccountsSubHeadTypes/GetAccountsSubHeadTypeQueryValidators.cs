using Accounting.Application.Repositories.Interfaces;
using FluentValidation;

namespace Accounting.Application.Queries.AccountsSubHeadTypes;

public class GetAccountsSubHeadTypeQueryValidators(
    IAccountSubHeadTypesRepository accountSubHeadTypesRepository
) : AbstractValidator<GetAccountsSubHeadTypeQuery>
{
    private readonly IAccountSubHeadTypesRepository _accountSubHeadTypesRepository =
        accountSubHeadTypesRepository;
}
