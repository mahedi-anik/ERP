using Accounting.Application.Repositories.Interfaces;
using FluentValidation;

namespace Accounting.Application.Queries.AccountsHeadTypes;

public class GetAccountsHeadTypeValidators(IAccountHeadTypesRepository accountHeadTypesRepository)
    : AbstractValidator<GetAccountsHeadTypeQuery>
{
    private readonly IAccountHeadTypesRepository _accountHeadTypesRepository =
        accountHeadTypesRepository;
}
