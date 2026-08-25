using System.Linq.Expressions;
using Application.DataModel.Context;
using Base.Application.Specifications.Interfaces;
using Base.Domain.Entities.Interface;

namespace Base.Application.Specifications;

public class FilterSpecification<TEntity>(Expression<Func<TEntity, bool>> baseExpression)
    : IFilterSpecification<TEntity>
    where TEntity : IEntityBase, new()
{
    public Expression<Func<TEntity, bool>> Criteria { get; protected set; } = baseExpression;

    public virtual IQueryable<TEntity> Apply(
        ApplicationDbContext dBContext,
        IQueryable<TEntity> dbSet,
        CancellationToken cancellationToken
    )
    {
        if (Criteria is not null)
        {
            dbSet = dbSet.Where(Criteria);
        }

        return dbSet;
    }
}
