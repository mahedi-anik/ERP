using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Application.Utilities;
using Base.Domain.Entities.Identity;
using FluentValidation;

namespace Identity.Application.Commands.Organizations;

public class AddOrganizationCommandValidator : AbstractValidator<AddOrganizationCommand>
{
    private readonly IGenericRepository _repository;

    public AddOrganizationCommandValidator(
        IAuthenticationContextProvider authenticationContextProvider,
        IGenericRepository repository
    )
    {
        _repository = repository;

        var authContext = authenticationContextProvider.GetAuthenticationContext();

        RuleFor(x => x)
            .Must(x => authContext.IsSuperAdminUser())
            .WithMessage(
                $"You don't have permission to {nameof(Organization)}, only super admin can."
            );

        RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .MustAsync(NotBeExistingName)
            .WithMessage(
                $"{nameof(Organization)} with this name already exists. Please consider updating the existing Organization or change name."
            );
    }

    private async Task<bool> NotBeExistingName(string organizationName, CancellationToken token)
    {
        var organizationNameExist = await _repository.ExistAsync<Organization>(x =>
            x.Name.Trim().ToLower() == organizationName.Trim().ToLower()
        );

        return !organizationNameExist;
    }
}
