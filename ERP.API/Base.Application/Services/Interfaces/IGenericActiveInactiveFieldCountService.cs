using System.Linq.Expressions;
using Base.Domain.Entities.Base;
using Base.Domain.Entities.Identity;
using Base.Domain.Entities.MasterData;

namespace Base.Application.Services.Interfaces;

public interface IGenericActiveInactiveFieldCountService
{
    Task<FieldCount[]> GetActiveInactiveFieldCounts<TEntity>(
        Expression<Func<Organization, bool>> dataFilters,
        string activeFieldName
    )
        where TEntity : AuditableEntityBase;
}
