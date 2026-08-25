using System.Linq.Expressions;
using Application.DataModel.Context;
using Base.Application.Specifications.Interfaces;
using Base.Domain.Entities.Interface;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Query;

namespace Base.Application.Repositories.Interfaces;

public interface IGenericRepository
{
    ApplicationDbContext GetDbContext();

    IQueryable<TEntity> GetAsQueryable<TEntity>(
        Expression<Func<TEntity, bool>> predicate = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> includes = null
    )
        where TEntity : class;

    Task<TEntity> ExecuteRawSQL<TEntity>(string sql)
        where TEntity : class;

    Task<int> ExecuteRawCommand(string command);

    TEntity ExecuteScalar<TEntity>(string sql, params SqlParameter[] parameters)
        where TEntity : class;

    Task<bool> ExistAsync<TEntity>(object id)
        where TEntity : class;

    Task<bool> ExistAsync<TEntity>(Expression<Func<TEntity, bool>> predicate)
        where TEntity : class;

    Task<bool> ExistAsync<TEntity>(IFilterSpecification<TEntity> specification)
        where TEntity : class, IEntityBase;

    Task<int> CountAsync<TEntity>(Expression<Func<TEntity, bool>> predicate)
        where TEntity : class;

    Task<decimal> SumAsync<TEntity>(
        IFilterSpecification<TEntity> specification,
        Expression<Func<TEntity, decimal>> selector,
        IQueryable<TEntity> dbset = null
    )
        where TEntity : class, IEntityBase;

    Task<decimal> SumAsync<TEntity, TResult>(
        IProjectionSpecification<TEntity, TResult> specification,
        Expression<Func<TResult, decimal>> selector
    )
        where TEntity : class, IEntityBase
        where TResult : class, new();

    Task<TEntity> FindAsync<TEntity>(
        object id,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> includes = null
    )
        where TEntity : class;

    Task<TEntity> FindAsync<TEntity>(
        Expression<Func<TEntity, bool>> dataFilters,
        string sortField = null,
        string sortOrder = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> includes = null
    )
        where TEntity : class;

    Task<(int Count, List<TEntity> Records)> FindManyAsync<TEntity>(
        Expression<Func<TEntity, bool>> dataFilters,
        int pageIndex,
        int pageSize,
        string sortField = null,
        string sortOrder = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> includes = null,
        IQueryable<TEntity> dbset = null
    )
        where TEntity : class;

    Task<(int Count, List<TEntity> Records)> FindManyAsync<TEntity>(
        IFilterSpecification<TEntity> specification,
        int pageIndex,
        int pageSize,
        string? sortField = null,
        string? sortOrder = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> includes = null
    //,List<string> fieldsOrNestedPaths = []
    )
        where TEntity : class, IEntityBase;

    Task<(int Count, List<TEntity> Records)> FindAllAsync<TEntity>(
        Expression<Func<TEntity, bool>> dataFilters,
        string sortField = null,
        string sortOrder = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> includes = null,
        IQueryable<TEntity> dbset = null
    )
        where TEntity : class;

    Task<(int Count, List<FEntity> Records)> FindManyAsync<TEntity, FEntity>(
        IProjectionSpecification<TEntity, FEntity> specification,
        int pageIndex,
        int pageSize,
        string? sortField = null,
        string? sortOrder = null
    )
        where TEntity : class, IEntityBase
        where FEntity : class, new();

    Task<(int Count, List<TEntity> Records)> FindAllAsync<TEntity>(
        IFilterSpecification<TEntity> specification,
        string? sortField = null,
        string? sortOrder = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> includes = null,
        IQueryable<TEntity> dbset = null
    )
        where TEntity : class, IEntityBase;

    void Add<TEntity>(TEntity entity)
        where TEntity : class;

    void AddRange<TEntity>(IEnumerable<TEntity> entities)
        where TEntity : class;

    Task<int> InsertAsync<TEntity>(TEntity entity)
        where TEntity : class;

    Task<int> InsertRangeAsync<TEntity>(IEnumerable<TEntity> entities)
        where TEntity : class;

    void UpdateState<TEntity>(TEntity entity)
        where TEntity : class;

    Task<int> UpdateAsync<TEntity>(TEntity entity)
        where TEntity : class;

    void Remove<TEntity>(TEntity entity)
        where TEntity : class;

    void RemoveRange<TEntity>(IEnumerable<TEntity> entities)
        where TEntity : class;

    Task<int> RemoveRange<TEntity>(Expression<Func<TEntity, bool>> predicate)
        where TEntity : class;

    Task<int> DeleteAsync<TEntity>(Expression<Func<TEntity, bool>> predicate)
        where TEntity : class;

    Task<int> DeleteAsync<TEntity>(TEntity entity)
        where TEntity : class;

    Task<int> DeleteByIdAsync<TEntity>(object id)
        where TEntity : class;

    Task<int> SaveChangesAsync();

    Task BeginTransactionAsync();

    Task CommitAsync();

    void Rollback();

    Task RollbackAsync();
}
