using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Utilities;
using Base.Application.Validators.Interface;
using Base.Shared.Constants;
using FluentValidation;

namespace Base.Application.Validators;

public class HasValidOrganizationContextValidator : AbstractValidator<IHasValidOrganizationContext>
{
    private readonly IAuthenticationContextProvider _authenticationContextProvider;

    public HasValidOrganizationContextValidator(
        IAuthenticationContextProvider authenticationContextProvider
    )
    {
        _authenticationContextProvider = authenticationContextProvider;

        RuleFor(x => x.OrganizationId)
            .Must(BeInOrganizationContextOrMustProvide)
            .WithMessage("User must be in proper Organization context.");
    }

    private bool BeInOrganizationContextOrMustProvide(string? organizationId)
    {
        var authContext = _authenticationContextProvider.GetAuthenticationContext();

        if (authContext.IsSuperAdminUser())
            return true;

        var userOrganizationId = authContext.User.OrganizationId;

        return organizationId.IsNullOrBlank()
            || organizationId == CommonConstants.QueryParam_All
            || organizationId == userOrganizationId;
    }
}
