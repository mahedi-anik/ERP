using Application.DataModel.Context;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.InventoryManagement;
using Base.Infrastructure.Repositories;
using InventoryManagement.Application.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace InventoryManagement.Infrastructure.Persistence;

public class WarehouseRepository(
    ApplicationDbContext dbContext,
    IAuthenticationContextProvider authenticationContextProvider,
    ApplicationDbContext applicationDbContext
) : BaseRepository<Warehouse>(dbContext), IWarehouseRepository
{
    #region Methods
    public async Task<bool> BeAnExistingWarehouse(string branchId, string warehouseName)
    {
        return await applicationDbContext.Warehouses.AnyAsync(x =>
            x.BranchId == branchId &&
            x.WarehouseName == warehouseName
        );
    }

    public async Task<Warehouse> CreateWarehouse(Warehouse warehouse)
    {
        var authCtx = authenticationContextProvider.GetAuthenticationContext();
        var warehouseEntity = new Warehouse
        {
            BranchId = warehouse.BranchId,
            WarehouseName = warehouse.WarehouseName,
            Location = warehouse.Location,
            ManagerName = warehouse.ManagerName,
            ContactNumber = warehouse.ContactNumber,
            IsActive = warehouse.IsActive,
            CreatedBy = authCtx.User.Id,
            CreatedDate = DateTime.UtcNow,
        };
        await InsertAsync(warehouseEntity);
        return warehouse;
    }

    public async Task<(long Count, Warehouse[] warehouses)> GetWarehouses(string searchTerm, int pageIndex, int pageSize)
    {
        Expression<Func<Warehouse, bool>> filter = null;

        if (!searchTerm.IsNullOrBlank())
        {
            filter = x => x.WarehouseName.ToLower().Contains(searchTerm.ToLower());
        }

        var count = await CountAsync(filter);

        var dbset = _dbSet.Include(i => i.Branch).AsQueryable();

        var warehouses = await FilterAsync(
            predicate: filter,
            pageIndex: pageIndex,
            pageSize: pageSize,
            dbset: dbset
        );

        return (
            count,
            warehouses is not null
                ? warehouses.ToArray()
                : Array.Empty<Warehouse>()
        );
    }

    public async Task<Warehouse> UpdateWarehouse(Warehouse warehouse)
    {
        var authCtx = authenticationContextProvider.GetAuthenticationContext();
        var warehouseEntity = await applicationDbContext.Warehouses.FirstOrDefaultAsync(a =>
                a.Id == warehouse.Id
            );
        if (warehouseEntity != null)
        {
            warehouseEntity.BranchId = warehouse.BranchId;
            warehouseEntity.WarehouseName = warehouse.WarehouseName;
            warehouseEntity.ManagerName = warehouse.ManagerName;
            warehouseEntity.Location = warehouse.Location;
            warehouseEntity.ContactNumber = warehouse.ContactNumber;
            warehouseEntity.IsActive = warehouse.IsActive;
            warehouseEntity.ModifiedDate = DateTime.UtcNow;
            warehouseEntity.ModifiedBy = authCtx.User?.Id;

            await UpdateAsync(warehouseEntity);
            return warehouseEntity;
        }
        return null;
    }

    #endregion
}
