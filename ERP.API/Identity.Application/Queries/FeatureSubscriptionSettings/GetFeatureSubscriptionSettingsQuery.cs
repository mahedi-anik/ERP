using Creolytix.Base.Domain.Enums;

namespace Creolytix.SubscriptionManagement.Application.Queries.FeatureSubscriptionSettings;

public class GetFeatureSubscriptionSettingsQuery : SubscriberQueryBase
{
    /// <summary>
    /// An array of optional feature types. Ideal for returning specific feature subscription settings for the subscriber.
    /// </summary>
    public FeatureType[]? FeatureTypes { get; set; }
}
