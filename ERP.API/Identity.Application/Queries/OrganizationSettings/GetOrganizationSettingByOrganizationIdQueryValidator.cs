using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Identity;
using FluentValidation;

namespace Identity.Application.Queries.OrganizationSettings;

public class GetOrganizationSettingByOrganizationIdQueryValidator
    : AbstractValidator<GetOrganizationSettingByOrganizationIdQuery>
{
    private readonly IGenericRepository _repository;

    public GetOrganizationSettingByOrganizationIdQueryValidator(IGenericRepository repository)
    {
        _repository = repository;

        RuleFor(x => x.OrganizationId)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .MustAsync(BeExistingOrganization)
            .WithMessage($"{nameof(OrganizationSetting)} doesn't exists.");
    }

    private async Task<bool> BeExistingOrganization(string organizationId, CancellationToken token)
    {
        var exist = await _repository.ExistAsync<Organization>(organizationId);

        return exist;
    }
}
