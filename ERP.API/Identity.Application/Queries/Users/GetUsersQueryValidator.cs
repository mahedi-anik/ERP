using Base.Application.Validators;
using FluentValidation;

namespace Identity.Application.Queries.Users;

public class GetUsersQueryValidator : AbstractValidator<GetUsersQuery>
{
    public GetUsersQueryValidator(
        HasValidOrganizationContextValidator hasValidOrganizationContextValidator
    )
    {
        Include(hasValidOrganizationContextValidator);

        RuleFor(x => x.PageIndex).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PageSize).GreaterThan(0);
    }
}
