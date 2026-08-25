using Application.DataModel.Context;
using Base.Domain.Entities.Interface;

namespace Base.Application.Specifications.Interfaces;

public interface IFilterSpecification<TEntity>
    where TEntity : IEntityBase
{
    IQueryable<TEntity> Apply(
        ApplicationDbContext dBContext,
        IQueryable<TEntity> data,
        CancellationToken cancellationToken
    );
}
