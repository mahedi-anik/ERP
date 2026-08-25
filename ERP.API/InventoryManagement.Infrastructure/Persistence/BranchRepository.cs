using Application.DataModel.Context;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.Company;
using Base.Infrastructure.Repositories;
using InventoryManagement.Application.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace InventoryManagement.Infrastructure.Persistence;

public class BranchRepository(
    ApplicationDbContext dbContext,
    IAuthenticationContextProvider authenticationContextProvider,
    ApplicationDbContext applicationDbContext
) : BaseRepository<Branch>(dbContext), IBranchRepository
{
    #region Methods
    public async Task<bool> BeAnExistingBranch(string branchName)
    {
        return await applicationDbContext.Branches.AnyAsync(x =>
            x.BranchName == branchName
        );
    }

    public async Task<Branch> CreateBranch(Branch branch)
    {
        var authCtx = authenticationContextProvider.GetAuthenticationContext();
        var branchEntity = new Branch
        {
            CompanyId = branch.CompanyId,
            BranchName = branch.BranchName,
            Address = branch.Address,
            PhoneNumber = branch.PhoneNumber,
            OptionalPhoneNumber = branch.OptionalPhoneNumber,
            Email = branch.Email,
            IsActive = branch.IsActive,
            CreatedBy = authCtx.User.Id,
            CreatedDate = DateTime.UtcNow,
        };
        await InsertAsync(branchEntity);
        return branch;
    }

    public async Task<(long Count, Branch[] branches)> GetBranches(string searchTerm, int pageIndex, int pageSize)
    {
        Expression<Func<Branch, bool>> filter = null;

        if (!searchTerm.IsNullOrBlank())
        {
            filter = x => x.BranchName.ToLower().Contains(searchTerm.ToLower());
        }

        var count = await CountAsync(filter);

        var dbset = _dbSet.Include(i => i.Company)
                    .AsQueryable();

        var branches = await FilterAsync(
            predicate: filter,
            pageIndex: pageIndex,
            pageSize: pageSize,
            dbset: dbset
        );

        return (
            count,
            branches is not null
                ? branches.ToArray()
                : Array.Empty<Branch>()
        );
    }

    public async Task<bool> IsSequenceIdExisting(int? sequenceId)
    {
        return await applicationDbContext.Branches.AnyAsync(x =>
            x.SequenceId == sequenceId
        );
    }

    public async Task<Branch> UpdateBranch(Branch branch)
    {
        var authCtx = authenticationContextProvider.GetAuthenticationContext();
        var branchEntity = await applicationDbContext.Branches.FirstOrDefaultAsync(a =>
                a.Id == branch.Id
            );
        if (branchEntity != null)
        {
            branchEntity.CompanyId = branch.CompanyId;
            branchEntity.BranchName = branch.BranchName;
            branchEntity.Address = branch.Address;
            branchEntity.PhoneNumber = branch.PhoneNumber;
            branchEntity.OptionalPhoneNumber = branch.OptionalPhoneNumber;
            branchEntity.Email = branch.Email;
            branchEntity.IsActive = branch.IsActive;
            branchEntity.ModifiedDate = DateTime.UtcNow;
            branchEntity.ModifiedBy = authCtx.User?.Id;

            await UpdateAsync(branchEntity);
            return branchEntity;
        }
        return null;
    }

    #endregion
}
