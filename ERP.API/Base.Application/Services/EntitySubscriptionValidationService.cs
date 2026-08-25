using System.Data;
using System.Linq.Expressions;
using Base.Application.Extensions;
using Base.Application.Helpers.Interfaces;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Application.Utilities;
using Base.Domain.Entities.Identity;
using Base.Domain.Enums;

namespace Base.Application.Services;

public class EntitySubscriptionValidationService(
    IAuthenticationContextProvider authenticationContextProvider,
    IGenericRepository genericRepository,
    IEntitySubscriptionSettingHelper entitySubscriptionSettingHelper,
    IOrganizationalContextDataFilterService organizationalContextDataFilterService
) : IEntitySubscriptionSettingValidationService
{
    #region Methods

    #region Public

    public async Task<(string EntityId, bool hasPermission)[]> CheckActiveEntitySubscription(
        EntityTypeEnum entityType,
        string[] entityIds
    )
    {
        switch (entityType)
        {
            case EntityTypeEnum.Organization:
            case EntityTypeEnum.Role:
            {
                return await CheckEntitySubscriptionForOrganizationRole(entityType, entityIds);
            }
            default:
            {
                return await CheckOtherEntitySubscription(
                    entityType: entityType,
                    entityIds: entityIds
                );
            }
        }
    }

    #endregion

    #region Private

    private async Task<(
        string EntityId,
        bool hasPermission
    )[]> CheckEntitySubscriptionForOrganizationRole(EntityTypeEnum entityType, string[] entityIds)
    {
        var authContext = authenticationContextProvider.GetAuthenticationContext();
        var userId = authContext.User.Id;

        Expression<Func<EntitySubscriptionSetting, bool>> dataFilters = x =>
            x.SubscriberId == userId
            && x.SubscriberType == SubscriberType.USER
            && x.EntityType == entityType;
        ;

        dataFilters = dataFilters.And(x => entityIds.Contains(x.EntityId));

        var (_, entitySubscriptionSettings) = await genericRepository.FindAllAsync(
            dataFilters: dataFilters
        );

        string[] entityIds_subscribed = [];

        // means the user is restricted to see only a select number of entities according to his roles
        if (entitySubscriptionSettings is not null && entitySubscriptionSettings.Count > 0)
        {
            entityIds_subscribed = [.. entitySubscriptionSettings.Select(x => x.EntityId)];
        }

        return
        [
            .. entityIds.Select(x =>
                (EntityId: x, hasPermission: entityIds_subscribed.Contains(x))
            ),
        ];
    }

    private async Task<(string EntityId, bool hasPermission)[]> CheckOtherEntitySubscription(
        EntityTypeEnum entityType,
        string[] entityIds
    )
    {
        string[] entityIds_subscribed = [];

        //if (entityType == EntityTypeEnum.Member)
        //{
        //    Expression<Func<Member, bool>> dataFilters = x => entityIds.Contains(x.Id);

        //    dataFilters =
        //        await organizationalContextDataFilterService.AddMemberOrganizationalContextDataFilter(
        //            dataFilters: dataFilters
        //        );

        //    var (_, deposits) = await genericRepository.FindAllAsync(dataFilters: dataFilters);

        //    entityIds_subscribed = [.. deposits.Select(x => x.Id)];
        //}
        //else if (entityType == EntityTypeEnum.Account)
        //{
        //    Expression<Func<Account, bool>> dataFilters = x => entityIds.Contains(x.Id);

        //    dataFilters =
        //        await organizationalContextDataFilterService.AddMemberOrganizationalContextDataFilter(
        //            dataFilters: dataFilters
        //        );

        //    var (_, deposits) = await genericRepository.FindAllAsync(dataFilters: dataFilters);

        //    entityIds_subscribed = [.. deposits.Select(x => x.Id)];
        //}
        //else if (entityType == EntityTypeEnum.Deposit)
        //{
        //    Expression<Func<Deposit, bool>> dataFilters = x => entityIds.Contains(x.Id);

        //    dataFilters =
        //        await organizationalContextDataFilterService.AddOrganizationalContextDataFilter(
        //            dataFilters: dataFilters
        //        );

        //    var memberids = await entitySubscriptionSettingHelper.GetSubscribedEntityIdsAsync(
        //        EntityTypeEnum.Member
        //    );

        //    dataFilters = dataFilters.And(f => f.Items.Any(x => memberids.Contains(x.MemberId)));

        //    var (_, deposits) = await genericRepository.FindAllAsync(dataFilters: dataFilters);

        //    entityIds_subscribed = [.. deposits.Select(x => x.Id)];
        //}
        //else if (entityType == EntityTypeEnum.Adjustment)
        //{
        //    Expression<Func<Adjustment, bool>> dataFilters = x => entityIds.Contains(x.Id);

        //    dataFilters =
        //        await organizationalContextDataFilterService.AddOrganizationalContextDataFilter(
        //            dataFilters: dataFilters
        //        );

        //    var memberids = await entitySubscriptionSettingHelper.GetSubscribedEntityIdsAsync(
        //        EntityTypeEnum.Member
        //    );

        //    dataFilters = dataFilters.And(f => f.Items.Any(x => memberids.Contains(x.MemberId)));

        //    var (_, deposits) = await genericRepository.FindAllAsync(dataFilters: dataFilters);

        //    entityIds_subscribed = [.. deposits.Select(x => x.Id)];
        //}

        return
        [
            .. entityIds.Select(x =>
                (EntityId: x, hasPermission: entityIds_subscribed.Contains(x))
            ),
        ];
    }

    public async Task<(
        bool entityRestrictionEnabled,
        bool hasPermission
    )> CheckUserEntitySubscription(EntityTypeEnum entityType, string[] userIds, string[] entityIds)
    {
        var entityIds_subscribed =
            await entitySubscriptionSettingHelper.GetSubscribedEntityIdsAsync(
                entityType: entityType
            );

        var entityRestrictionEnabled = false;
        var hasPermission = false;

        // if there are some entity subscriptions check if any of the entity ids sent are outside of that or not
        if (entityIds_subscribed is not null && entityIds_subscribed.Length != 0)
        {
            entityRestrictionEnabled = true;
            hasPermission = entityIds.TrueForAll(x => entityIds_subscribed.Contains(x));
        }

        return (entityRestrictionEnabled, hasPermission);
    }

    #endregion

    #endregion
}
