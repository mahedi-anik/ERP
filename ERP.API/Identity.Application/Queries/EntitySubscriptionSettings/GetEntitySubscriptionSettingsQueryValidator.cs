using Base.Application.Extensions;
using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Identity;
using FluentValidation;

namespace Identity.Application.Queries.EntitySubscriptionSettings;

public class GetEntitySubscriptionSettingsQueryValidator
    : AbstractValidator<GetEntitySubscriptionSettingsQuery>
{
    private readonly IGenericRepository _genericRepository;

    public GetEntitySubscriptionSettingsQueryValidator(IGenericRepository genericRepository)
    {
        _genericRepository = genericRepository;

        RuleFor(x => x.SubscriberId).NotNull().NotEmpty();

        RuleFor(x => x.SubscriberId)
            .MustAsync(BeAnExistingSubscriber)
            .When(x => !x.SubscriberId.IsNullOrBlank())
            .WithMessage(
                $"{nameof(GetEntitySubscriptionSettingsQuery.SubscriberId)} doesn't exist."
            );

        RuleFor(x => x.EntityType)
            .IsInEnum()
            .WithMessage($"{nameof(GetEntitySubscriptionSettingsQuery.EntityType)} invalid.");
    }

    private async Task<bool> BeAnExistingSubscriber(string id, CancellationToken token)
    {
        return await BeAnExistingOrganization(id: id) || await BeAnExistingRole(id: id);
    }

    private async Task<bool> BeAnExistingOrganization(string id)
    {
        return await _genericRepository.ExistAsync<Organization>(id: id);
    }

    private async Task<bool> BeAnExistingRole(string id)
    {
        return await _genericRepository.ExistAsync<AppRole>(id);
    }
}
