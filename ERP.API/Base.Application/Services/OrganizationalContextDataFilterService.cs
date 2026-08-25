using System.Linq.Expressions;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Application.Utilities;
using Base.Domain.Entities.Identity;
using Base.Domain.Entities.Interface;
using Base.Domain.Enums;
using Base.Shared.Constants;

namespace Base.Application.Services;

public class OrganizationalContextDataFilterService(
    IAuthenticationContextProvider authenticationContextProvider,
    IGenericRepository genericRepository
) : IOrganizationalContextDataFilterService
{
    public async Task<Expression<Func<TEntity, bool>>> AddOrganizationalContextDataFilter<TEntity>(
        Expression<Func<TEntity, bool>> dataFilters,
        string? organizationId = null
    )
        where TEntity : IOrganizationalEntityBase
    {
        var authContext = authenticationContextProvider.GetAuthenticationContext();

        organizationId =
            !organizationId.IsNullOrBlank() && organizationId != CommonConstants.QueryParam_All
                ? organizationId
                : authContext.GetOrganizationId();

        //if user has permission to access organization data
        var hasPermissionToAccessOrganizationalContext =
            authContext.IsSuperAdminUser()
            || await genericRepository.ExistAsync<EntitySubscriptionSetting>(x =>
                x.SubscriberId == authContext.User.Id
                && x.SubscriberType == SubscriberType.USER
                && x.EntityId == organizationId
                && x.EntityType == EntityTypeEnum.Organization
            );

        //if user does not have permission to access organization data, set organizationId to null to filter out data for his owwn organization.
        if (!hasPermissionToAccessOrganizationalContext)
            organizationId = null;

        dataFilters =
            OrganizationalContextDataFilterUtility.AddOrganizationalSharableContxtDataFilter(
                dataFilters: dataFilters,
                authContext: authContext,
                organizationId: organizationId
            );

        return dataFilters;
    }
}
