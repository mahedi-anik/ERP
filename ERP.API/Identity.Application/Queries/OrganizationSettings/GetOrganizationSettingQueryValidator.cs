using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Identity;
using FluentValidation;

namespace Identity.Application.Queries.OrganizationSettings;

public class GetOrganizationSettingQueryValidator : AbstractValidator<GetOrganizationSettingQuery>
{
    private readonly IGenericRepository _repository;

    public GetOrganizationSettingQueryValidator(IGenericRepository repository)
    {
        _repository = repository;

        RuleFor(x => x.Id)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .MustAsync(BeExistingOrganizationSettings)
            .WithMessage($"{nameof(OrganizationSetting)} doesn't exists.");
    }

    private async Task<bool> BeExistingOrganizationSettings(string id, CancellationToken token)
    {
        var exist = await _repository.ExistAsync<OrganizationSetting>(id);

        return exist;
    }
}
