using Base.Application.Extensions;
using FluentValidation;
using Identity.Application.Repositories.Interfaces;

namespace Identity.Application.Commands.Features;

public class AddFeatureRoleMapsCommandValidator : AbstractValidator<AddFeatureRoleMapsCommand>
{
    private readonly IAppFeatureRepository _featureRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IFeatureRoleMapRepository _featureRoleMapRepository;

    public AddFeatureRoleMapsCommandValidator(
        IFeatureRoleMapRepository featureRoleMapRepository,
        IAppFeatureRepository featureRepository,
        IRoleRepository roleRepository
    )
    {
        _featureRoleMapRepository = featureRoleMapRepository;
        _featureRepository = featureRepository;
        _roleRepository = roleRepository;

        RuleFor(x => x.Features).NotNull().NotEmpty();

        RuleForEach(x => x.Features)
            .MustAsync(BeAnExistingFeature)
            .WithMessage("Feature not exists.")
            .When(x => x.Features is not null && x.Features.Any());

        RuleFor(x => x.RoleId).NotNull().NotEmpty();

        RuleFor(x => x.RoleId)
            .MustAsync(BeAnExistingRole)
            .WithMessage("Role doesn't exist.")
            .When(x => !x.RoleId.IsNullOrBlank());

        //RuleFor(x => x)
        //    .MustAsync(NotBeAnExistingFeatureRoleMap)
        //    .WithMessage("Feature Role Map already exist.")
        //    .When(x => !x.FeatureId.IsNullOrBlank() && !x.RoleId.IsNullOrBlank());
    }

    //private bool BeAnExistingRequestUri(string requestUri)
    //{
    //    return EndpointRoutes.GetEndpointRoutes().Contains(requestUri.ToLower());
    //}

    private async Task<bool> BeAnExistingFeature(string featureId, CancellationToken arg)
    {
        return await _featureRepository.ExistAsync(f => f.Id == featureId);
    }

    private async Task<bool> BeAnExistingRole(string roleId, CancellationToken arg)
    {
        return await _roleRepository.ExistAsync(f => f.Id == roleId);
    }

    //private async Task<bool> NotBeAnExistingFeatureRoleMap(AddFeatureRoleMapsCommand command, CancellationToken arg)
    //{
    //    return !await _featureRoleMapRepository.ExistAsync(f => f.FeatureId == command.FeatureId && f.RoleId == command.RoleId);
    //}
}
