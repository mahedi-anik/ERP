using Base.Application.Validators;
using FluentValidation;

namespace Identity.Application.Queries.Roles;

public class GetRolesQueryValidator : AbstractValidator<GetRolesQuery>
{
    public GetRolesQueryValidator(HasValidOrganizationContextValidator hasValidOrganizationContextValidator)
    {
        Include(hasValidOrganizationContextValidator);
    }
}
