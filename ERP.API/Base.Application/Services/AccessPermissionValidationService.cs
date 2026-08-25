using System.Linq.Expressions;
using Base.Application.Repositories.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Domain.Entities.Base;
using Base.Domain.Enums;

namespace Base.Application.Services;

public class AccessPermissionValidationService(
    IGenericRepository repository,
    IOrganizationalContextDataFilterService accessPermissionDataFilterService,
    IFeatureSubscriptionValidationService featureSubscriptionValidationService
) : IAccessPermissionValidationService
{
    public async Task<bool> MustHaveViewPermission<TEntity>(string id, CancellationToken token)
        where TEntity : OrganizationalEntityBase
    {
        Expression<Func<TEntity, bool>> dataFilters = x => x.Id == id;

        dataFilters = await accessPermissionDataFilterService.AddOrganizationalContextDataFilter(
            dataFilters: dataFilters
        );

        return await repository.ExistAsync(predicate: dataFilters);
    }

    public async Task<bool> MustHaveEditPermission<TEntity>(string id, CancellationToken token)
        where TEntity : OrganizationalEntityBase
    {
        var hasEntityAccessPermission = await MustHaveViewPermission<TEntity>(id: id, token: token);

        var hasEditFeatureSubscription =
            await featureSubscriptionValidationService.CheckIfUserHasFeatureSubscription<TEntity>(
                ModuleActionEnum.Edit.ToString()
            );

        return hasEntityAccessPermission && hasEditFeatureSubscription;
    }

    public async Task<bool> MustHaveDeletePermission<TEntity>(string id, CancellationToken token)
        where TEntity : OrganizationalEntityBase
    {
        var hasEntityAccessPermission = await MustHaveViewPermission<TEntity>(id: id, token: token);

        var hasDeleteFeatureSubscription =
            await featureSubscriptionValidationService.CheckIfUserHasFeatureSubscription<TEntity>(
                ModuleActionEnum.Delete.ToString()
            );

        return hasEntityAccessPermission && hasDeleteFeatureSubscription;
    }
}
