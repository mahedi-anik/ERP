using Application.DataModel.Context;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.InventoryManagement;
using Base.Infrastructure.Repositories;
using InventoryManagement.Application.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace InventoryManagement.Infrastructure.Persistence;

public class SupplierRepository(
    ApplicationDbContext dbContext,
    IAuthenticationContextProvider authenticationContextProvider,
    ApplicationDbContext applicationDbContext
) : BaseRepository<Supplier>(dbContext), ISupplierRepository
{
    #region Methods
    public async Task<bool> BeAnExistingSupplier(string branchId, string supplierName)
    {
        return await applicationDbContext.Suppliers.AnyAsync(x =>
            x.BranchId == branchId &&
            x.SupplierName == supplierName
        );
    }

    public async Task<Supplier> CreateSupplier(Supplier supplier)
    {
        var authCtx = authenticationContextProvider.GetAuthenticationContext();
        var supplierEntity = new Supplier
        {
            BranchId = supplier.BranchId,
            TransactionHeadId = supplier.TransactionHeadId,
            SupplierName = supplier.SupplierName,
            Mobile = supplier.Mobile,
            Email = supplier.Email,
            ContactPersonName = supplier.ContactPersonName,
            ContactPersonMobile = supplier.ContactPersonMobile,
            Address = supplier.Address,
            IsActive = supplier.IsActive,
            CreatedBy = authCtx.User.Id,
            CreatedDate = DateTime.UtcNow,
        };
        await InsertAsync(supplierEntity);
        return supplier;
    }

    public async Task<(long Count, Supplier[] suppliers)> GetSuppliers(string searchTerm, int pageIndex, int pageSize)
    {
        Expression<Func<Supplier, bool>> filter = null;

        if (!searchTerm.IsNullOrBlank())
        {
            filter = x => x.SupplierName.ToLower().Contains(searchTerm.ToLower());
        }

        var count = await CountAsync(filter);

        var dbset = _dbSet.Include(i => i.Branch)
                    .Include(i => i.TransactionHead)
                    .AsQueryable();

        var suppliers = await FilterAsync(
            predicate: filter,
            pageIndex: pageIndex,
            pageSize: pageSize,
            dbset: dbset
        );

        return (
            count,
            suppliers is not null
                ? suppliers.ToArray()
                : Array.Empty<Supplier>()
        );
    }

    public async Task<Supplier> UpdateSupplier(Supplier supplier)
    {
        var authCtx = authenticationContextProvider.GetAuthenticationContext();
        var supplierEntity = await applicationDbContext.Suppliers.FirstOrDefaultAsync(a =>
                a.Id == supplier.Id
            );
        if (supplierEntity != null)
        {
            supplierEntity.BranchId = supplier.BranchId;
            supplierEntity.TransactionHeadId = supplier.TransactionHeadId;
            supplierEntity.SupplierName = supplier.SupplierName;
            supplierEntity.Mobile = supplier.Mobile;
            supplierEntity.Email = supplier.Email;
            supplierEntity.ContactPersonName = supplier.ContactPersonName;
            supplierEntity.ContactPersonMobile = supplier.ContactPersonMobile;
            supplierEntity.Address = supplier.Address;
            supplierEntity.IsActive = supplier.IsActive;
            supplierEntity.ModifiedDate = DateTime.UtcNow;
            supplierEntity.ModifiedBy = authCtx.User?.Id;

            await UpdateAsync(supplierEntity);
            return supplierEntity;
        }
        return null;
    }
    #endregion
}
