using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Application.Utilities;
using Base.Domain.Entities.Identity;
using FluentValidation;

namespace Identity.Application.Commands.Organizations;

public class UpdateOrganizationCommandValidator : AbstractValidator<UpdateOrganizationCommand>
{
    private readonly IGenericRepository _repository;

    public UpdateOrganizationCommandValidator(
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

        RuleFor(x => x.Id)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .MustAsync(BeExistingOrganization)
            .WithMessage($"{nameof(Organization)} not exists.");

        RuleFor(x => x.Name).NotNull().NotEmpty();

        RuleFor(x => x)
            .MustAsync(NotBeExistingOrganizationName)
            .WithMessage($"{nameof(Organization)} with this name already exists.")
            .When(x => !x.Name.IsNullOrBlank());
    }

    private async Task<bool> BeExistingOrganization(string id, CancellationToken token)
    {
        var organizationExist = await _repository.ExistAsync<Organization>(x => x.Id == id);

        return organizationExist;
    }

    private async Task<bool> NotBeExistingOrganizationName(
        UpdateOrganizationCommand command,
        CancellationToken token
    )
    {
        var organizationNameExist = await _repository.ExistAsync<Organization>(x =>
            x.Name.Trim().ToLower() == command.Name.Trim().ToLower() && x.Id != command.Id
        );

        return !organizationNameExist;
    }
}
