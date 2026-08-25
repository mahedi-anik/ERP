using System.Linq.Expressions;
using Base.Domain.Entities.Interface;

namespace Base.Application.Services.Interfaces;

public interface IOrganizationalContextDataFilterService
{
    Task<Expression<Func<TEntity, bool>>> AddOrganizationalContextDataFilter<TEntity>(
        Expression<Func<TEntity, bool>> dataFilters,
        string? organizationId = null
    )
        where TEntity : IOrganizationalEntityBase;
}
