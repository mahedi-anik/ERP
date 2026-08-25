using System.Linq.Expressions;
using Base.Application.Repositories.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Application.Utilities;
using Base.Domain.Entities.Base;
using Base.Domain.Entities.Identity;
using Base.Domain.Entities.MasterData;

namespace Base.Application.Services;

public class GenericActiveInactiveFieldCountService(IGenericRepository repository)
    : IGenericActiveInactiveFieldCountService
{
    #region Methods

    public async Task<FieldCount[]> GetActiveInactiveFieldCounts<TEntity>(
        Expression<Func<Organization, bool>> dataFilters,
        string activeFieldName
    )
        where TEntity : AuditableEntityBase
    {
        var activeDatafilters = dataFilters;

        var inactiveDatafilters = dataFilters;

        activeDatafilters.And(x => x.IsActive);
        activeDatafilters.And(x => !x.IsActive);

        int activeCount = await repository.CountAsync(activeDatafilters);
        int inActiveCount = await repository.CountAsync(inactiveDatafilters);

        return FieldCountUtility.AddActiveInactiveTotalCounts(
            activeCount: activeCount,
            inActiveCount: inActiveCount
        );
    }

    #endregion
}
