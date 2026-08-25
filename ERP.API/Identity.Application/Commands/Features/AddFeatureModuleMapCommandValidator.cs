using Base.Application.Extensions;
using FluentValidation;
using Identity.Application.Repositories.Interfaces;

namespace Identity.Application.Commands.Features;

public class AddFeatureModuleMapCommandValidator : AbstractValidator<AddFeatureModuleMapCommand>
{
    private readonly IAppFeatureRepository _featureRepository;
    private readonly IAppModuleRepository _moduleRepository;
    private readonly IFeatureModuleMapRepository _featureModuleMapRepository;

    public AddFeatureModuleMapCommandValidator(
        IFeatureModuleMapRepository featureModuleMapRepository,
        IAppFeatureRepository featureRepository,
        IAppModuleRepository moduleRepository
    )
    {
        _featureModuleMapRepository = featureModuleMapRepository;
        _featureRepository = featureRepository;
        _moduleRepository = moduleRepository;

        RuleFor(x => x.FeatureId).NotNull().NotEmpty();

        RuleFor(x => x.FeatureId)
            .MustAsync(BeAnExistingFeature)
            .WithMessage("Feature not exists.")
            .When(x => !x.FeatureId.IsNullOrBlank());

        RuleFor(x => x.ModuleId).NotNull().NotEmpty();

        RuleFor(x => x.ModuleId)
            .MustAsync(BeAnExistingRole)
            .WithMessage("Role doesn't exist.")
            .When(x => !x.ModuleId.IsNullOrBlank());

        RuleFor(x => x)
            .MustAsync(NotBeAnExistingFeatureRoleMap)
            .WithMessage("Feature Role Map already exist.")
            .When(x => !x.FeatureId.IsNullOrBlank() && !x.ModuleId.IsNullOrBlank());
    }

    private async Task<bool> BeAnExistingFeature(string featureId, CancellationToken arg)
    {
        return await _featureRepository.ExistAsync(f => f.Id == featureId);
    }

    private async Task<bool> BeAnExistingRole(string roleId, CancellationToken arg)
    {
        return await _moduleRepository.ExistAsync(f => f.Id == roleId);
    }

    private async Task<bool> NotBeAnExistingFeatureRoleMap(
        AddFeatureModuleMapCommand command,
        CancellationToken arg
    )
    {
        return !await _featureModuleMapRepository.ExistAsync(f =>
            f.FeatureId == command.FeatureId && f.ModuleId == command.ModuleId
        );
    }
}
