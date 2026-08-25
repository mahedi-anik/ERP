using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Application.Utilities;
using Base.Domain.Entities.Identity;
using FluentValidation;

namespace Identity.Application.Commands.Organizations;

public class DeleteOrganizationCommandValidator : AbstractValidator<DeleteOrganizationCommand>
{
    private readonly IGenericRepository _repository;

    public DeleteOrganizationCommandValidator(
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
            .MustAsync(BeExistingOrganizationPaymentRule)
            .WithMessage($"{nameof(Organization)} doesn't exists.");
    }

    private async Task<bool> BeExistingOrganizationPaymentRule(string id, CancellationToken token)
    {
        var exist = await _repository.ExistAsync<Organization>(id);

        return exist;
    }
}
