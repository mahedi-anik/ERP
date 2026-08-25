using System.Linq.Expressions;

namespace Base.Application.Services.Interfaces;

public interface IOrganizationalContextAwareDataFilterService
{
    Task<Expression<Func<TEntity, bool>>> AddContextAwareDataFilter<TEntity>(
        Expression<Func<TEntity, bool>> dataFilters,
        string? organizationId = null,
        string? memberId = null
    );
}
