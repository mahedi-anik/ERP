using System.Linq.Expressions;
using Base.Application.Repositories.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Application.Validators;
using Base.Domain.Entities.Identity;
using FluentValidation;

namespace Identity.Application.Commands.Roles;

public class UpdateRoleCommandValidator : AbstractValidator<UpdateRoleCommand>
{
    private readonly IGenericRepository _genericRepository;
    private readonly IOrganizationalContextDataFilterService _organizationalContextDataFilterService;

    public UpdateRoleCommandValidator(
        IGenericRepository genericRepository,
        HasValidOrganizationContextValidator hasValidOrganizationalContext,
        IOrganizationalContextDataFilterService organizationalContextDataFilterService
    )
    {
        _genericRepository = genericRepository;
        _organizationalContextDataFilterService = organizationalContextDataFilterService;

        Include(hasValidOrganizationalContext);

        RuleFor(x => x.Id)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .MustAsync(BeAnExistingRole)
            .WithMessage("Role doesn't exists.");

        RuleFor(x => x.Features)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .MustAsync(BeExistingFeatures)
            .WithMessage(x =>
                $"{nameof(UpdateRoleCommand.Features)} {string.Join(",", GetMissmatchFeatures(x.Features))} not exists."
            );
    }

    private async Task<bool> BeAnExistingRole(string id, CancellationToken arg2)
    {
        Expression<Func<AppRole, bool>> dataFilters = x => x.Id == id;

        dataFilters =
            await _organizationalContextDataFilterService.AddOrganizationalContextDataFilter(
                dataFilters
            );

        return await _genericRepository.ExistAsync(dataFilters);
    }

    private async Task<bool> BeExistingFeatures(string[] features, CancellationToken arg2)
    {
        var featureCount = await _genericRepository.CountAsync<AppFeature>(x =>
            features.Any(f => f == x.Id)
        );

        return featureCount == features.Length;
    }

    private List<string> GetMissmatchFeatures(string[] features)
    {
        var (_, appFeatures) = _genericRepository
            .FindAllAsync<AppFeature>(x => features.Any(f => f == x.Id))
            .Result;

        var missingFeatures = features.Except(appFeatures.Select(x => x.Id)).ToList();

        return missingFeatures;
    }
}
