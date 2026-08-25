using Creolytix.Base.Domain.Enums;

namespace Creolytix.SubscriptionManagement.Application.Queries.FeatureSubscriptionSettings;

public class CheckActiveFeatureSubscriptionQuery
{
    /// <summary>
    /// For checking specific feature subscription settings for the user's role or organization.
    /// </summary>
    public FeatureType[] FeatureTypes { get; set; } = [];
}
