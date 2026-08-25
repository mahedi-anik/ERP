using System.Linq.Expressions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Query;

namespace Base.Application.Repositories.Interfaces;

public interface IBaseRepository<TEntity>
    where TEntity : class
{
    IQueryable<TEntity> GetAsQueryable(
        Expression<Func<TEntity, bool>> filter = null,
        int page = 0,
        int? pageSize = null
    );

    Task<int> ExecuteRawCommand(string command);
    Task<T> ExecuteRawSQL<T>(string sql)
        where T : class;
    T ExecuteScalar<T>(string sql, params SqlParameter[] parameters);

    Task<bool> ExistAsync(object id);
    Task<bool> ExistAsync(Expression<Func<TEntity, bool>> predicate);
    Task<int> CountAsync(Expression<Func<TEntity, bool>>? predicate);

    Task<TEntity?> FindAsync(
        object id,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? includes = null
    );
    Task<TEntity> FindAsync(
        Expression<Func<TEntity, bool>> predicate,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> includes = null
    );

    Task<List<TEntity>> FilterAsync(
        Expression<Func<TEntity, bool>> predicate,
        int pageIndex = 0,
        int? pageSize = null,
        string sortField = null,
        string sortOrder = null,
        IQueryable<TEntity>? dbset = null
    );
    Task<IEnumerable<TEntity>> GetAllAsync();

    void Add(TEntity entity);
    Task AddRangeAsync(IEnumerable<TEntity> entities);

    Task<int> InsertAsync(TEntity entity);
    Task<int> InsertRangeAsync(IEnumerable<TEntity> entities);

    void Attach(TEntity entity);

    void UpdateState(TEntity entity);
    Task<int> UpdateAsync(TEntity entity);

    void Remove(TEntity entity);
    Task RemoveRange(Expression<Func<TEntity, bool>> predicate);
    Task<int> DeleteAsync(Expression<Func<TEntity, bool>> predicate);
    Task<int> DeleteAsync(TEntity entity);
    Task<int> DeleteByIdAsync(object id);

    Task SaveChangesAsync();

    Task BeginTransactionAsync();

    Task CommitAsync();

    void Rollback();

    Task RollbackAsync();
}
