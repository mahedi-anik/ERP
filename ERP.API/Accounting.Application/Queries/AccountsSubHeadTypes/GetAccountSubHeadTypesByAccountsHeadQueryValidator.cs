using Accounting.Application.Repositories.Interfaces;
using FluentValidation;

namespace Accounting.Application.Queries.AccountsSubHeadTypes;

public class GetAccountSubHeadTypesByAccountsHeadQueryValidator(
    IAccountSubHeadTypesRepository accountSubHeadTypesRepository
) : AbstractValidator<GetAccountSubHeadTypesByAccountsHeadQuery>
{
    private readonly IAccountSubHeadTypesRepository _accountSubHeadTypesRepository =
        accountSubHeadTypesRepository;
}
