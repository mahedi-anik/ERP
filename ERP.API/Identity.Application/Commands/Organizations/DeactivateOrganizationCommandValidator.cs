using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Application.Utilities;
using Base.Domain.Entities.Identity;
using FluentValidation;

namespace Identity.Application.Commands.Organizations;

public class DeactivateOrganizationCommandValidator
    : AbstractValidator<DeactivateOrganizationCommand>
{
    public DeactivateOrganizationCommandValidator(
        IAuthenticationContextProvider authenticationContextProvider,
        IGenericRepository repository
    )
    {
        var authContext = authenticationContextProvider.GetAuthenticationContext();

        RuleFor(x => x)
            .Must(x => authContext.IsSuperAdminUser())
            .WithMessage(
                $"You don't have permission to {nameof(Organization)}, only super admin can."
            );
    }
}
