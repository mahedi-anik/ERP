using Application.DataModel.Context;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.InventoryManagement;
using Base.Infrastructure.Repositories;
using InventoryManagement.Application.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace InventoryManagement.Infrastructure.Persistence;

public class SalesOrderRepository(
    ApplicationDbContext dbContext,
    IAuthenticationContextProvider authenticationContextProvider,
    ApplicationDbContext applicationDbContext
) : BaseRepository<SalesOrder>(dbContext), ISalesOrderRepository
{
    public async Task<SalesOrder> CreateSalesOrder(SalesOrder salesOrder)
    {
        var authCtx = authenticationContextProvider.GetAuthenticationContext();

        salesOrder.CreatedDate = DateTime.UtcNow;
        salesOrder.CreatedBy = authCtx.User.Id;

        await InsertAsync(salesOrder);

        // Return a fresh entity with explicit includes but WITHOUT circular references
        var createdOrder = await _dbContext.SalesOrders
            .Include(po => po.Branch)
            .Include(po => po.Employee)
            .Include(po => po.Customer)
            .Include(po => po.SalesOrderDetails)
                .ThenInclude(d => d.Product)
            .AsNoTracking() // Important: detach the entity to prevent tracking issues
            .FirstOrDefaultAsync(po => po.Id == salesOrder.Id);

        return createdOrder;
    }

    public async Task<(long Count, SalesOrder[] salesOrders)> GetSalesOrders(string searchTerm, int pageIndex, int pageSize)
    {
        Expression<Func<SalesOrder, bool>> filter = null;

        if (!searchTerm.IsNullOrBlank())
        {
            filter = x => x.InvoiceNo.ToLower().Contains(searchTerm.ToLower());
        }

        var count = await CountAsync(filter);

        var dbset = _dbSet
                    .AsNoTracking()
                    .Include(i => i.Branch)
                    .Include(i => i.Customer)
                    .Include(i => i.Employee)
                    .Include(i => i.SalesOrderDetails)
                    .AsQueryable();

        var salesOrders = await FilterAsync(
            predicate: filter,
            pageIndex: pageIndex,
            pageSize: pageSize,
            dbset: dbset
        );

        return (
            count,
            salesOrders is not null
                ? salesOrders.ToArray()
                : Array.Empty<SalesOrder>()
        );

    }

    public async Task<(long Count, SalesOrder[] salesOrders)> GetSalesOrdersByBranch(string branchId)
    {
        Expression<Func<SalesOrder, bool>> filter = f =>
            f.BranchId == branchId;

        var count = await CountAsync(filter);

        var salesOrders = await FilterAsync(filter);

        return (
            count,
            salesOrders is not null
                ? salesOrders.ToArray()
                : Array.Empty<SalesOrder>()
        );
    }

    public async Task<SalesOrder> UpdateSalesOrder(SalesOrder salesOrder)
    {
        var authCtx = authenticationContextProvider.GetAuthenticationContext();
        salesOrder.ModifiedDate = DateTime.UtcNow;
        salesOrder.ModifiedBy = authCtx.User.Id;
        await UpdateAsync(salesOrder);
        return salesOrder;
    }
    public new async Task<SalesOrder?> FindAsync(
        object id,
        System.Func<IQueryable<SalesOrder>, Microsoft.EntityFrameworkCore.Query.IIncludableQueryable<SalesOrder, object>>? includes = null
    )
    {
        if (includes is not null)
        {
            return await base.FindAsync(id, includes);
        }

        var idStr = id?.ToString();

        return await _dbContext.SalesOrders
            .Include(po => po.Branch)
            .Include(po => po.Employee)
            .Include(po => po.Customer)
            .Include(po => po.SalesOrderDetails)
                .ThenInclude(d => d.Product)
            .FirstOrDefaultAsync(po => po.Id == idStr);
    }
}
