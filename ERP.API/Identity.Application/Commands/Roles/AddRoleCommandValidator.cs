using System.Linq.Expressions;
using Base.Application.Extensions;
using Base.Application.Repositories.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Application.Validators;
using Base.Domain.Entities.Identity;
using FluentValidation;
using Identity.Application.Repositories.Interfaces;

namespace Identity.Application.Commands.Roles;

public class AddRoleCommandValidator : AbstractValidator<AddRoleCommand>
{
    private readonly IGenericRepository _genericRepository;
    private readonly IAppFeatureRepository _featureRepository;
    private readonly IOrganizationalContextDataFilterService _organizationalContextDataFilterService;

    public AddRoleCommandValidator(
        IGenericRepository genericRepository,
        IFeatureEndpointMapRepository featureClaimRepository,
        IAppFeatureRepository featureRepository,
        HasValidOrganizationContextValidator hasValidOrganizationalContext,
        IOrganizationalContextDataFilterService organizationalContextDataFilterService
    )
    {
        _genericRepository = genericRepository;
        _featureRepository = featureRepository;
        _organizationalContextDataFilterService = organizationalContextDataFilterService;

        Include(hasValidOrganizationalContext);

        RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .MustAsync(NotBeAnExistingRoleName)
            .WithMessage("Role already exists.")
            .When(x => !x.Name.IsNullOrBlank());

        RuleFor(x => x.Features)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .MustAsync(BeAnExistingFeature)
            .WithMessage("Feature doesn't exist.")
            .When(x => x.Features != null && x.Features.Length != 0);
    }

    private async Task<bool> NotBeAnExistingRoleName(string name, CancellationToken arg2)
    {
        Expression<Func<AppRole, bool>> dataFilters = x => x.Name == name;

        dataFilters =
            await _organizationalContextDataFilterService.AddOrganizationalContextDataFilter(
                dataFilters
            );

        return !await _genericRepository.ExistAsync(predicate: dataFilters);
    }

    private async Task<bool> BeAnExistingFeature(string[] features, CancellationToken arg2)
    {
        features = [.. features.Distinct()];

        var featureCount = await _featureRepository.CountAsync(x => features.Any(f => f == x.Name));

        return features.Length == featureCount;
    }
}
