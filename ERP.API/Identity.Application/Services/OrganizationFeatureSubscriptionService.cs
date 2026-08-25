using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Identity;
using Identity.Application.Services.Interfaces;

namespace Identity.Application.Services;

public class OrganizationFeatureSubscriptionService(IGenericRepository repository)
    : IOrganizationFeatureService
{
    public async Task AddOrUpdateOrganizationFeatureMaps(
        Organization organization,
        string[] features
    )
    {
        // remove existing organization feature subscriptions.
        await repository.DeleteAsync<OrganizationFeatureMap>(x =>
            x.OrganizationId == organization.Id
        );

        var featureOrganizationMaps = new List<OrganizationFeatureMap>();

        foreach (var feature in features.Distinct())
        {
            var featureOrganizationMap = new OrganizationFeatureMap()
            {
                OrganizationId = organization.Id,
                Organization = organization,
                FeatureId = feature,
            };

            featureOrganizationMaps.Add(featureOrganizationMap);
        }

        await repository.InsertRangeAsync(featureOrganizationMaps);
    }
}
