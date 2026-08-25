using Application.DataModel.Context;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.InventoryManagement;
using Base.Infrastructure.Repositories;
using InventoryManagement.Application.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace InventoryManagement.Infrastructure.Persistence;

public class PurchaseOrderRepository(
    ApplicationDbContext dbContext,
    IAuthenticationContextProvider authenticationContextProvider,
    ApplicationDbContext applicationDbContext
) : BaseRepository<PurchaseOrder>(dbContext), IPurchaseOrderRepository
{
    public async Task<PurchaseOrder> CreatePurchaseOrder(PurchaseOrder purchaseOrder)
    {
        var authCtx = authenticationContextProvider.GetAuthenticationContext();

        purchaseOrder.CreatedDate = DateTime.UtcNow;
        purchaseOrder.CreatedBy = authCtx.User.Id;

        await InsertAsync(purchaseOrder);

        // Return a fresh entity with explicit includes but WITHOUT circular references
        var createdOrder = await _dbContext.PurchaseOrders
            .Include(po => po.Branch)
            .Include(po => po.Supplier)
            .Include(po => po.Warehouse)
            .Include(po => po.PurchaseOrderDetails)
                .ThenInclude(d => d.Product)
            .AsNoTracking() // Important: detach the entity to prevent tracking issues
            .FirstOrDefaultAsync(po => po.Id == purchaseOrder.Id);

        return createdOrder;
    }

    public async Task<(long Count, PurchaseOrder[] purchaseOrders)> GetPurchaseOrders(string searchTerm, int pageIndex, int pageSize)
    {
        Expression<Func<PurchaseOrder, bool>> filter = null;

        if (!searchTerm.IsNullOrBlank())
        {
            filter = x => x.ChallanNo.ToLower().Contains(searchTerm.ToLower());
        }

        var count = await CountAsync(filter);

        var dbset = _dbSet
                    .AsNoTracking()
                    .Include(i => i.Branch)
                    .Include(i => i.Supplier)
                    .Include(i => i.Warehouse)
                    .Include(i => i.PurchaseOrderDetails)
                    .AsQueryable();

        var purchaseOrders = await FilterAsync(
            predicate: filter,
            pageIndex: pageIndex,
            pageSize: pageSize,
            dbset: dbset
        );

        return (
            count,
            purchaseOrders is not null
                ? purchaseOrders.ToArray()
                : Array.Empty<PurchaseOrder>()
        );

    }

    public async Task<(long Count, PurchaseOrder[] purchaseOrders)> GetPurchaseOrdersByBranch(string branchId)
    {
        Expression<Func<PurchaseOrder, bool>> filter = f =>
            f.BranchId == branchId;

        var count = await CountAsync(filter);

        var purchaseOrders = await FilterAsync(filter);

        return (
            count,
            purchaseOrders is not null
                ? purchaseOrders.ToArray()
                : Array.Empty<PurchaseOrder>()
        );
    }

    public async Task<PurchaseOrder> UpdatePurchaseOrder(PurchaseOrder purchaseOrder)
    {
        var authCtx = authenticationContextProvider.GetAuthenticationContext();
        purchaseOrder.ModifiedDate = DateTime.UtcNow;
        purchaseOrder.ModifiedBy = authCtx.User.Id;
        await UpdateAsync(purchaseOrder);
        return purchaseOrder;
    }
    public new async Task<PurchaseOrder?> FindAsync(
        object id,
        System.Func<IQueryable<PurchaseOrder>, Microsoft.EntityFrameworkCore.Query.IIncludableQueryable<PurchaseOrder, object>>? includes = null
    )
    {
        if (includes is not null)
        {
            return await base.FindAsync(id, includes);
        }

        var idStr = id?.ToString();

        return await _dbContext.PurchaseOrders
            .Include(po => po.Branch)
            .Include(po => po.Supplier)
            .Include(po => po.Warehouse)
            .Include(po => po.PurchaseOrderDetails)
                .ThenInclude(d => d.Product)
            .FirstOrDefaultAsync(po => po.Id == idStr);
    }
}
