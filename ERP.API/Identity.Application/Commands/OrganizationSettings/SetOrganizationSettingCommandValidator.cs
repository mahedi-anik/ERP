using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Identity;
using FluentValidation;

namespace Identity.Application.Commands.OrganizationSettings;

public class SetOrganizationSettingCommandValidator
    : AbstractValidator<SetOrganizationSettingCommand>
{
    private readonly IGenericRepository _repository;

    public SetOrganizationSettingCommandValidator(IGenericRepository repository)
    {
        _repository = repository;

        RuleFor(x => x.OrganizationId)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .MustAsync(BeExistingOrganization)
            .WithMessage($"{nameof(Organization)} not exist.");
    }

    private async Task<bool> BeExistingOrganization(string organizationId, CancellationToken token)
    {
        var organizationExist = await _repository.ExistAsync<Organization>(organizationId);

        return organizationExist;
    }
}
