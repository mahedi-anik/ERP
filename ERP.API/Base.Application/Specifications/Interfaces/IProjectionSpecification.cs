using Application.DataModel.Context;
using Base.Domain.Entities.Interface;

namespace Base.Application.Specifications.Interfaces;

/// <summary>
///
/// </summary>
/// <typeparam name="TEntity"></typeparam>
/// <typeparam name="TFEntity"></typeparam>
public interface IProjectionSpecification<in TEntity, FEntity>
    where TEntity : class, IEntityBase
    where FEntity : class, new()
{
    IQueryable<FEntity> Apply(ApplicationDbContext dBContext, CancellationToken cancellationToken);
}
