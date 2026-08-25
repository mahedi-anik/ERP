using Base.Domain.Entities.Base;

namespace Base.Application.Services.Interfaces;

public interface IFeatureSubscriptionValidationService
{
    Task<bool> CheckActiveFeatureSubscription(string featureId);

    Task<bool> CheckIfUserHasFeatureSubscription<TEntity>(string? action) where TEntity : EntityBase;
}
