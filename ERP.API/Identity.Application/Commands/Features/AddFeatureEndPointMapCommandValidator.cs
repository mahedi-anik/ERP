using Base.Application.Extensions;
using FluentValidation;
using Identity.Application.Repositories.Interfaces;

namespace Identity.Application.Commands.Features;

public class AddFeatureEndpointMapCommandValidator : AbstractValidator<AddFeatureEndpointMapCommand>
{
    private readonly IAppFeatureRepository _featureRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IFeatureModuleMapRepository _featureRoleMapRepository;

    public AddFeatureEndpointMapCommandValidator(
        IFeatureModuleMapRepository featureRoleMapRepository,
        IAppFeatureRepository featureRepository,
        IRoleRepository roleRepository
    )
    {
        _featureRoleMapRepository = featureRoleMapRepository;
        _featureRepository = featureRepository;
        _roleRepository = roleRepository;

        RuleFor(x => x.FeatureId).NotNull().NotEmpty();

        RuleFor(x => x.FeatureId)
            .MustAsync(BeAnExistingFeature)
            .WithMessage("Feature not exists.")
            .When(x => !x.FeatureId.IsNullOrBlank());

        RuleFor(x => x.Controller).NotNull().NotEmpty();

        RuleFor(x => x.Action).NotNull().NotEmpty();

        RuleFor(x => x.ResourcePath).NotNull().NotEmpty();
    }

    private async Task<bool> BeAnExistingFeature(string featureId, CancellationToken arg)
    {
        return await _featureRepository.ExistAsync(f => f.Id == featureId);
    }

    //private bool BeAnExistingRequestUri(string requestUri)
    //{
    //    return EndpointRoutes.GetEndpointRoutes().Contains(requestUri.ToLower());
    //}
}
