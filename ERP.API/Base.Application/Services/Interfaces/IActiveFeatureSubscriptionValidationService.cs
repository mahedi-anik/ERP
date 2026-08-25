using Creolytix.Base.Domain.Enums;

namespace Base.Application.Services.Interfaces;

public interface IActiveFeatureSubscriptionValidationService
{
    Task<List<(FeatureType FeatureType, bool HasPermission)>> CheckActiveFeatureSubscriptions(
        bool isForAuthor = true,
        params FeatureType[] featureTypes
    );

    Task<bool> CheckActiveFeatureSubscription(
        bool isForAuthor = true,
        params FeatureType[] featureTypes
    );
}
