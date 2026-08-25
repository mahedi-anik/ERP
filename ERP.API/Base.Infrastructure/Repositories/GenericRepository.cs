using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using Application.DataModel.Context;
using Base.Application.Extensions;
using Base.Application.Repositories.Interfaces;
using Base.Application.Specifications.Interfaces;
using Base.Domain.Entities.Interface;
using Base.Domain.Entities.System;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Storage;

namespace Base.Infrastructure.Repositories;

public class GenericRepository(ApplicationDbContext context) : IGenericRepository
{
    protected readonly ApplicationDbContext _dbContext =
        context ?? throw new ArgumentNullException(nameof(context));
    private bool _isTransaction;
    private bool _isTransactionDisposed;
    private IDbContextTransaction _transaction;

    public async Task<TEntity> ExecuteRawSQL<TEntity>(string sql)
        where TEntity : class
    {
        var result = await _dbContext
            .Set<TEntity>()
            .FromSqlInterpolated($"{sql}")
            .FirstOrDefaultAsync();

        return result;
    }

    public ApplicationDbContext GetDbContext()
    {
        return _dbContext;
    }

    public IQueryable<TEntity> GetAsQueryable<TEntity>(
        Expression<Func<TEntity, bool>> predicate = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> includes = null
    )
        where TEntity : class
    {
        IQueryable<TEntity> query = _dbContext.Set<TEntity>();

        if (predicate != null)
        {
            query = query.Where(predicate);
        }
        // Apply the includes if provided
        if (includes != null)
        {
            query = includes(query);
        }

        return query;
    }

    public async Task<int> ExecuteRawCommand(string command)
    {
        return await _dbContext.Database.ExecuteSqlRawAsync(command);
    }

    public TEntity ExecuteScalar<TEntity>(string sql, params SqlParameter[] parameters)
        where TEntity : class
    {
        var result = _dbContext.Set<RetVal<TEntity>>().FromSqlRaw(sql, parameters).ToList();

        return result.Count != 0 ? result.First().Column1 : default;
    }

    public async Task<bool> ExistAsync<TEntity>(object id)
        where TEntity : class
    {
        var entity = await _dbContext.Set<TEntity>().FindAsync(id);

        return entity != null;
    }

    public async Task<bool> ExistAsync<TEntity>(Expression<Func<TEntity, bool>> predicate)
        where TEntity : class
    {
        var query = _dbContext.Set<TEntity>().AsQueryable();

        if (predicate != null)
            query = query.Where(predicate);

        return await query.AnyAsync();
    }

    public async Task<bool> ExistAsync<TEntity>(IFilterSpecification<TEntity> specification)
        where TEntity : class, IEntityBase
    {
        var query = _dbContext.Set<TEntity>().AsQueryable();

        query = specification.Apply(_dbContext, query, default);

        //if (predicate != null)
        //    query = query.Where(predicate);

        return await query.AnyAsync();
    }

    public async Task<int> CountAsync<TEntity>(Expression<Func<TEntity, bool>>? predicate)
        where TEntity : class
    {
        var query = _dbContext.Set<TEntity>().AsQueryable();

        if (predicate != null)
            query = query.Where(predicate);

        return await query.CountAsync();
    }

    public async Task<decimal> SumAsync<TEntity>(
        IFilterSpecification<TEntity> specification,
        Expression<Func<TEntity, decimal>> selector,
        IQueryable<TEntity> dbset = null
    )
        where TEntity : class, IEntityBase
    {
        var query = dbset ?? _dbContext.Set<TEntity>();

        query = specification.Apply(_dbContext, query, default);

        return await query.SumAsync(selector);
    }

    public async Task<decimal> SumAsync<TEntity, TResult>(
        IProjectionSpecification<TEntity, TResult> specification,
        Expression<Func<TResult, decimal>> selector
    )
        where TEntity : class, IEntityBase
        where TResult : class, new()
    {
        var query = specification.Apply(_dbContext, default);

        return await query.SumAsync(selector);
    }

    public async Task<TEntity?> FindAsync<TEntity>(
        object id,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> includes = null
    )
        where TEntity : class
    {
        // Start with the base query (DbSet)
        IQueryable<TEntity> query = _dbContext.Set<TEntity>();

        // Apply the includes if provided
        if (includes != null)
        {
            query = includes(query);
        }

        // Perform the query using a primary key filter
        return await query.FirstOrDefaultAsync(entity =>
            EF.Property<object>(entity, "Id").Equals(id)
        );

        //return await _dbContext.Set<TEntity>().FindAsync(id);
    }

    public async Task<TEntity?> FindAsync<TEntity>(
        Expression<Func<TEntity, bool>> predicate,
        string? sortField = null,
        string? sortOrder = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> includes = null
    )
        where TEntity : class
    {
        var query = _dbContext.Set<TEntity>().AsQueryable();

        // Apply the includes if provided
        if (includes != null)
        {
            query = includes(query);
        }

        if (!string.IsNullOrEmpty(sortField))
        {
            if (sortOrder == "desc")
                query = query.OrderByDescending(x => EF.Property<object>(x, sortField));
            else
                query = query.OrderBy(x => EF.Property<object>(x, sortField));
        }

        return await query.FirstOrDefaultAsync(predicate);
    }

    public async Task<(int Count, List<TEntity> Records)> FindManyAsync<TEntity>(
        Expression<Func<TEntity, bool>>? dataFilters,
        int pageIndex,
        int pageSize,
        string? sortField = null,
        string? sortOrder = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> includes = null,
        IQueryable<TEntity> dbset = null
    //,List<string> fieldsOrNestedPaths = []
    )
        where TEntity : class
    {
        var query = dbset ?? _dbContext.Set<TEntity>();

        if (dataFilters != null)
        {
            query = query.Where(dataFilters);
        }

        var count = await query.CountAsync();

        // Apply the includes if provided
        if (includes != null)
        {
            query = includes(query);
        }

        if (!string.IsNullOrEmpty(sortField))
        {
            if (sortField.Contains('.'))
            {
                bool isDescending =
                    sortOrder?.Equals("desc", StringComparison.OrdinalIgnoreCase) ?? false;
                query = query.OrderByDynamic(sortField, isDescending);

                //var query1 = _dbContext
                //    .DepositItems.Where("City == @0 and Orders.Count >= @1", "London", 10)
                //    .OrderBy("CompanyName")
                //    .Select("new(CompanyName as Name, Phone)");
            }
            else
            {
                if (sortOrder == "desc")
                    query = query.OrderByDescending(x => EF.Property<object>(x, sortField));
                else
                    query = query.OrderBy(x => EF.Property<object>(x, sortField));
            }
        }

        if (pageIndex > -1 && pageSize > 0)
        {
            query = query.Skip(pageIndex * pageSize).Take(pageSize); //(pageIndex - 1)
        }

        var records = await query.ToListAsync();

        return (count, records);
    }

    public async Task<(int Count, List<TEntity> Records)> FindManyAsync<TEntity>(
        IFilterSpecification<TEntity> specification,
        int pageIndex,
        int pageSize,
        string? sortField = null,
        string? sortOrder = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> includes = null
    //,List<string> fieldsOrNestedPaths = []
    )
        where TEntity : class, IEntityBase
    {
        var query = _dbContext.Set<TEntity>().AsQueryable();

        query = specification.Apply(_dbContext, query, default);

        var count = await query.CountAsync();

        // Apply the includes if provided
        if (includes != null)
        {
            query = includes(query);
        }

        if (!string.IsNullOrEmpty(sortField))
        {
            if (sortField.Contains('.'))
            {
                bool isDescending =
                    sortOrder?.Equals("desc", StringComparison.OrdinalIgnoreCase) ?? false;
                query = query.OrderByDynamic(sortField, isDescending);

                //var query1 = _dbContext
                //    .DepositItems.Where("City == @0 and Orders.Count >= @1", "London", 10)
                //    .OrderBy("CompanyName")
                //    .Select("new(CompanyName as Name, Phone)");
            }
            else
            {
                if (sortOrder == "desc")
                    query = query.OrderByDescending(x => EF.Property<object>(x, sortField));
                else
                    query = query.OrderBy(x => EF.Property<object>(x, sortField));
            }
        }

        if (pageIndex > -1 && pageSize > 0)
        {
            query = query.Skip(pageIndex * pageSize).Take(pageSize); //(pageIndex - 1)
        }

        var records = await query.ToListAsync();

        return (count, records);
    }

    public async Task<(int Count, List<FEntity> Records)> FindManyAsync<TEntity, FEntity>(
        IProjectionSpecification<TEntity, FEntity> specification,
        int pageIndex,
        int pageSize,
        string? sortField = null,
        string? sortOrder = null
    )
        where TEntity : class, IEntityBase
        where FEntity : class, new()
    {
        var dbSet = _dbContext.Set<TEntity>().AsQueryable();

        var query = specification.Apply(_dbContext, default);

        var count = await query.CountAsync();

        if (!string.IsNullOrEmpty(sortField))
        {
            if (sortField.Contains('.'))
            {
                bool isDescending =
                    sortOrder?.Equals("desc", StringComparison.OrdinalIgnoreCase) ?? false;
                query = query.OrderByDynamic(sortField, isDescending);

                //var query1 = _dbContext
                //    .DepositItems.Where("City == @0 and Orders.Count >= @1", "London", 10)
                //    .OrderBy("CompanyName")
                //    .Select("new(CompanyName as Name, Phone)");
            }
            else
            {
                if (sortOrder == "desc")
                    query = query.OrderByDescending(x => EF.Property<object>(x, sortField));
                else
                    query = query.OrderBy(x => EF.Property<object>(x, sortField));
            }
        }

        if (pageIndex > -1 && pageSize > 0)
        {
            query = query.Skip(pageIndex * pageSize).Take(pageSize); //(pageIndex - 1)
        }

        var records = await query.ToListAsync();

        return (count, records);
    }

    public async Task<List<dynamic>> GetProjectedAsync<TEntity>(
        IQueryable<TEntity> source,
        List<string> columns
    )
    {
        var selector = "new (" + string.Join(", ", columns) + ")";
        return await source.Select(selector).ToDynamicListAsync();
    }

    public async Task<(int Count, List<TEntity> Records)> FindAllAsync<TEntity>(
        Expression<Func<TEntity, bool>>? dataFilters,
        string? sortField = null,
        string? sortOrder = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> includes = null,
        IQueryable<TEntity> dbset = null
    )
        where TEntity : class
    {
        var query = dbset ?? _dbContext.Set<TEntity>();

        if (dataFilters != null)
        {
            query = query.Where(dataFilters);
        }

        var count = await query.CountAsync();

        //if (sortField != null && (sortOrder is not null || sortOrder == "asc"))
        //{
        //    if (sortOrder is not null || sortOrder == "asc")
        //        query = query.OrderBy(x => sortField);
        //    if (sortOrder == "desc")
        //        query = query.OrderByDescending(x => sortField);
        //}
        if (!string.IsNullOrEmpty(sortField))
        {
            if (sortOrder == "desc")
                query = query.OrderByDescending(x => EF.Property<object>(x, sortField));
            else
                query = query.OrderBy(x => EF.Property<object>(x, sortField));
        }

        // Apply the includes if provided
        if (includes != null)
        {
            query = includes(query);
        }

        var records = await query.ToListAsync();

        return (count, records);
    }

    public async Task<(int Count, List<TEntity> Records)> FindAllAsync<TEntity>(
        IFilterSpecification<TEntity> specification,
        string? sortField = null,
        string? sortOrder = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> includes = null,
        IQueryable<TEntity> dbset = null
    )
        where TEntity : class, IEntityBase
    {
        var query = _dbContext.Set<TEntity>().AsQueryable();

        query = specification.Apply(_dbContext, query, default);

        var count = await query.CountAsync();

        //if (sortField != null && (sortOrder is not null || sortOrder == "asc"))
        //{
        //    if (sortOrder is not null || sortOrder == "asc")
        //        query = query.OrderBy(x => sortField);
        //    if (sortOrder == "desc")
        //        query = query.OrderByDescending(x => sortField);
        //}
        if (!string.IsNullOrEmpty(sortField))
        {
            if (sortOrder == "desc")
                query = query.OrderByDescending(x => EF.Property<object>(x, sortField));
            else
                query = query.OrderBy(x => EF.Property<object>(x, sortField));
        }

        // Apply the includes if provided
        if (includes != null)
        {
            query = includes(query);
        }

        var records = await query.ToListAsync();

        return (count, records);
    }

    public void Add<TEntity>(TEntity entity)
        where TEntity : class
    {
        _dbContext.Set<TEntity>().Add(entity);
    }

    public void AddRange<TEntity>(IEnumerable<TEntity> entities)
        where TEntity : class
    {
        _dbContext.Set<TEntity>().AddRange(entities);
    }

    public async Task<int> InsertAsync<TEntity>(TEntity entity)
        where TEntity : class
    {
        Add(entity);

        return await SaveChangesAsync();
    }

    public async Task<int> InsertRangeAsync<TEntity>(IEnumerable<TEntity> entities)
        where TEntity : class
    {
        AddRange(entities);

        return await SaveChangesAsync();
    }

    public void UpdateState<TEntity>(TEntity entity)
        where TEntity : class
    {
        _dbContext.Entry(entity).State = EntityState.Modified;
    }

    public async Task<int> UpdateAsync<TEntity>(TEntity entity)
        where TEntity : class
    {
        _dbContext.Entry(entity).State = EntityState.Modified;
        return await _dbContext.SaveChangesAsync();
    }

    public void Remove<TEntity>(TEntity entity)
        where TEntity : class
    {
        _dbContext.Set<TEntity>().Remove(entity);
    }

    public void RemoveRange<TEntity>(IEnumerable<TEntity> entities)
        where TEntity : class
    {
        _dbContext.Set<TEntity>().RemoveRange(entities);
    }

    public async Task<int> RemoveRange<TEntity>(Expression<Func<TEntity, bool>> predicate)
        where TEntity : class
    {
        var (count, records) = await FindAllAsync(predicate);

        if (records is null || records.Count == 0)
            return 0;

        _dbContext.Set<TEntity>().RemoveRange(records);

        return count;
    }

    public async Task<int> DeleteAsync<TEntity>(Expression<Func<TEntity, bool>> predicate)
        where TEntity : class
    {
        var count = await RemoveRange(predicate);

        if (count > 0)
        {
            await _dbContext.SaveChangesAsync();
        }

        return count;
    }

    public async Task<int> DeleteAsync<TEntity>(TEntity entity)
        where TEntity : class
    {
        _dbContext.Entry(entity).State = EntityState.Deleted;

        return await _dbContext.SaveChangesAsync();
    }

    public async Task<int> DeleteByIdAsync<TEntity>(object id)
        where TEntity : class
    {
        var entityToDelete = await FindAsync<TEntity>(id);

        if (entityToDelete is not null)
        {
            return await DeleteAsync(entityToDelete);
        }

        return 0;
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _dbContext.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        _isTransaction = true;
        _transaction = await _dbContext.Database.BeginTransactionAsync();
    }

    public async Task CommitAsync()
    {
        await SaveChangesAsync();
        await _transaction.CommitAsync();
        await _transaction.DisposeAsync();
        _isTransactionDisposed = true;
    }

    public void Rollback()
    {
        if (_transaction != null && !_isTransactionDisposed)
        {
            _transaction.Rollback();
            _transaction.Dispose();
            _isTransactionDisposed = true;
        }
    }

    public async Task RollbackAsync()
    {
        if (_transaction != null && !_isTransactionDisposed)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _isTransactionDisposed = true;
        }
    }

    public void Dispose()
    {
        Rollback();
        _dbContext.Dispose();
    }

    public async ValueTask DisposeAsync()
    {
        await RollbackAsync();
        await _dbContext.DisposeAsync();
    }
}
