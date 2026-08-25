using System.Linq.Expressions;
using Base.Application.Extensions;
using Base.Domain.Entities.Identity;
using Base.Domain.Entities.Interface;
using Base.Shared.Constants;

namespace Base.Application.Utilities;

public static class OrganizationalContextDataFilterUtility
{
    public static Expression<
        Func<TEntity, bool>
    > AddOrganizationalSharableContxtDataFilter<TEntity>(
        Expression<Func<TEntity, bool>> dataFilters,
        AuthenticationContext authContext,
        string? organizationId = null
    )
        where TEntity : IOrganizationalEntityBase
    {
        var isSuperAdmin = authContext.IsSuperAdminUser();
        organizationId ??= authContext.GetOrganizationId();

        if (isSuperAdmin && organizationId == SeedDataConstants.Organization_ID_SuperOrganization)
        {
            return dataFilters;
        }

        dataFilters = dataFilters.And(x => x.OrganizationId == organizationId);

        return dataFilters;
    }

    public static Expression<
        Func<TEntity, bool>
    > AddMemberOrganizationalSharableContxtDataFilter<TEntity>(
        Expression<Func<TEntity, bool>> dataFilters,
        AuthenticationContext authContext,
        string? organizationId = null,
        string? memberId = null
    )
        where TEntity : IMemberOrganizationalEntityBase
    {
        AddOrganizationalSharableContxtDataFilter(
            dataFilters: dataFilters,
            authContext: authContext,
            organizationId: organizationId
        );

        var isSuperAdmin = authContext.IsSuperAdminUser();
        var isTenantAdmin = authContext.IsTenantAdminUser();

        if (!isSuperAdmin && !isTenantAdmin)
        {
            if (!memberId.IsNullOrBlank())
            {
                dataFilters = dataFilters.And(x =>
                    x.CreatedBy == authContext.User.Id || x.MemberId == memberId //commented because of DepositResult.
                );
            }
            else
            {
                dataFilters = dataFilters.And(x => x.CreatedBy == authContext.User.Id);
            }
        }

        return dataFilters;
    }
}
