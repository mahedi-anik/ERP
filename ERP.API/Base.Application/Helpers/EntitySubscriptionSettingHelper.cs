using System.Data;
using System.Linq.Expressions;
using Base.Application.Helpers.Interfaces;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Application.Utilities;
using Base.Domain.Entities.Identity;
using Base.Domain.Enums;

namespace Base.Application.Helpers;

public class EntitySubscriptionSettingHelper(
    IAuthenticationContextProvider authenticationContextProvider,
    IGenericRepository genericRepository
) : IEntitySubscriptionSettingHelper
{
    #region Methods

    #region Public

    public async Task<string[]> GetSubscribedEntityIdsAsync(EntityTypeEnum entityType)
    {
        var authContext = authenticationContextProvider.GetAuthenticationContext();

        if (authContext.IsSuperAdminUser() || authContext.IsTenantAdminUser())
        {
            return await GetAccessibleEntityIdsForSuperAdminUser(entityType);
        }

        return await GetAccessibleEntityIdsForUser(entityType);
    }

    #endregion

    #region Private

    private async Task<string[]> GetAccessibleEntityIdsForSuperAdminUser(EntityTypeEnum entityType)
    {
        //if (entityType == EntityTypeEnum.Member)
        //{
        //    var dataFilters = await memberDataFilterService.MapDataFilters(
        //        request: new(Id: "", SearchTerm: "", OrganizationId: null)
        //    );

        //    var (_, records) = await genericRepository.FindAllAsync(
        //        specification: new MemberSubscriptionSpecification<Member>(
        //            baseExpression: dataFilters,
        //            authContext: authenticationContextProvider.GetAuthenticationContext(),
        //            organizationId: null
        //        )
        //    );

        //    return records.Count > 0 ? [.. records.Select(x => x.Id)] : [];
        //}
        //else
        //{
        //    return [];
        //}

        return [];
    }

    private async Task<string[]> GetAccessibleEntityIdsForUser(EntityTypeEnum entityType)
    {
        // entity subscription is only role wise
        var authContext = authenticationContextProvider.GetAuthenticationContext();

        var userId = authContext.User.Id;
        string[] entityIds_subscribed = [];

        var dataFilters = PrepareDataFilters(entityType: entityType, userId: userId);

        var (entitySubscriptionSettingsCount, entitySubscriptionSettings) =
            await genericRepository.FindAllAsync(dataFilters: dataFilters);

        // means the user is restricted to see only a select number of entities according to his roles
        if (entitySubscriptionSettingsCount > 0)
        {
            entityIds_subscribed = [.. entitySubscriptionSettings.Select(x => x.EntityId)];
        }

        return entityIds_subscribed ?? [];
    }

    private static Expression<Func<EntitySubscriptionSetting, bool>> PrepareDataFilters(
        EntityTypeEnum entityType,
        string userId
    )
    {
        Expression<Func<EntitySubscriptionSetting, bool>> dataFilters = x =>
            x.SubscriberId == userId
            && x.SubscriberType == SubscriberType.USER
            && x.EntityType == entityType;

        return dataFilters;
    }

    #endregion

    #endregion
}
