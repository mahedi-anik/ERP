using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Application.Utilities;
using Base.Domain.Entities.Base;
using Base.Domain.Entities.Identity;
using Base.Shared.Constants;

namespace Base.Application.Services;

public class FeatureSubscriptionValidationService(
    IAuthenticationContextProvider authenticationContextProvider,
    IGenericRepository genericRepository
) : IFeatureSubscriptionValidationService
{
    public async Task<bool> CheckActiveFeatureSubscription(string featureId)
    {
        //get roles of user.
        var roleIds = authenticationContextProvider
            .GetAuthenticationContext()
            .User.UserRoles.Select(x => x.RoleId)
            .ToArray();

        if (roleIds.Any(x => x == BuiltInRoles.SuperAdmin))
        {
            var featureExist = await genericRepository.ExistAsync<AppFeature>(x =>
                x.Id == featureId
            );

            return featureExist;
        }
        else
        {
            var featureRolePermissionExist = await genericRepository.ExistAsync<FeatureRoleMap>(f =>
                roleIds.Any(x => x == f.RoleId) && f.FeatureId == featureId
            );

            return featureRolePermissionExist;
        }
    }

    public async Task<bool> CheckIfUserHasFeatureSubscription<TEntity>(string? action)
        where TEntity : EntityBase
    {
        var featureType = FeatureMapperUtility.GetEntityTypeFeatureId<TEntity>(action: action);

        if (featureType is null)
        {
            return false;
        }

        var hasEditFeatureSubscription = await CheckActiveFeatureSubscription(
            featureId: featureType
        );

        return hasEditFeatureSubscription;
    }
}
