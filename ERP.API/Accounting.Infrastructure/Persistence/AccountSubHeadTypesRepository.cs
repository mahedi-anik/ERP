using System.Linq.Expressions;
using Accounting.Application.Repositories.Interfaces;
using Application.DataModel.Context;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.Accounting;
using Base.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Infrastructure.Persistence;

public class AccountSubHeadTypesRepository(
    ApplicationDbContext dbContext,
    IAuthenticationContextProvider authenticationContextProvider,
    ApplicationDbContext ApplicationDbContext
) : BaseRepository<AccountSubHeadTypes>(dbContext), IAccountSubHeadTypesRepository
{
    #region Fields
    private readonly IAuthenticationContextProvider _authenticationContextProvider =
        authenticationContextProvider;
    private readonly ApplicationDbContext _applicationDbContext = ApplicationDbContext;

    #endregion
    #region Ctor
    #endregion

    #region Methods

    public async Task<bool> BeAnExistingAccountSubHeadTypes(
        string? accountHeadTypeId,
        string accountSubHeadTypeName
    )
    {
        return await _applicationDbContext.AccountSubHeadTypes.AnyAsync(x =>
            x.AccountHeadTypeId == accountHeadTypeId
            && x.AccountSubHeadTypeName == accountSubHeadTypeName
        );
    }

    public async Task<AccountSubHeadTypes> CreateAccountSubHeadTypes(
        AccountSubHeadTypes accountSubHeadTypes
    )
    {
        var authCtx = _authenticationContextProvider.GetAuthenticationContext();
        var accountSubHeadTypesEntity = new AccountSubHeadTypes
        {
            AccountHeadTypeId = accountSubHeadTypes.AccountHeadTypeId,
            AccountSubHeadTypeName = accountSubHeadTypes.AccountSubHeadTypeName,
            IsActive = accountSubHeadTypes.IsActive,
            CreatedBy = authCtx.User.Id,
            CreatedDate = DateTime.UtcNow,
        };
        await InsertAsync(accountSubHeadTypesEntity);
        return accountSubHeadTypes;
    }

    public async Task<(
        long Count,
        AccountSubHeadTypes[] accountSubHeadTypes
    )> GetAccountSubHeadTypes(string searchTerm, int pageIndex, int pageSize)
    {
        Expression<Func<AccountSubHeadTypes, bool>> filter = null;

        if (!searchTerm.IsNullOrBlank())
        {
            filter = x => x.AccountSubHeadTypeName.ToLower().Contains(searchTerm.ToLower());
        }

        var count = await CountAsync(filter);

        var dbset = _dbSet.Include(i => i.AccountHeadTypes).AsQueryable();

        var accountSubHeadTypes = await FilterAsync(
            predicate: filter,
            pageIndex: pageIndex,
            pageSize: pageSize,
            dbset: dbset
        );

        return (
            count,
            accountSubHeadTypes is not null
                ? accountSubHeadTypes.ToArray()
                : Array.Empty<AccountSubHeadTypes>()
        );
    }

    public async Task<(
        long Count,
        AccountSubHeadTypes[] accountSubHeadTypes
    )> GetAccountSubHeadTypesByAccountsHead(string accountHeadTypeId)
    {
        Expression<Func<AccountSubHeadTypes, bool>> filter = f =>
            f.AccountHeadTypeId == accountHeadTypeId;

        var count = await CountAsync(filter);

        var accountSubHeadTypes = await FilterAsync(filter);

        return (
            count,
            accountSubHeadTypes is not null
                ? accountSubHeadTypes.ToArray()
                : Array.Empty<AccountSubHeadTypes>()
        );
    }

    public async Task<AccountSubHeadTypes> UpdateAccountSubHeadTypes(
        AccountSubHeadTypes accountSubHeadTypes
    )
    {
        var authCtx = _authenticationContextProvider.GetAuthenticationContext();
        var accountSubHeadTypesEntity =
            await _applicationDbContext.AccountSubHeadTypes.FirstOrDefaultAsync(a =>
                a.Id == accountSubHeadTypes.Id
            );
        if (accountSubHeadTypesEntity != null)
        {
            accountSubHeadTypesEntity.AccountHeadTypeId = accountSubHeadTypes.AccountHeadTypeId;
            accountSubHeadTypesEntity.AccountSubHeadTypeName =
                accountSubHeadTypes.AccountSubHeadTypeName;
            accountSubHeadTypesEntity.IsActive = accountSubHeadTypes.IsActive;
            accountSubHeadTypesEntity.ModifiedDate = DateTime.UtcNow;
            accountSubHeadTypesEntity.ModifiedBy = authCtx.User?.Id;

            await UpdateAsync(accountSubHeadTypesEntity);
            return accountSubHeadTypesEntity;
        }
        return null;
    }

    public async Task<bool> DeleteAccountSubHeadTypes(string id)
    {
        var authCtx = _authenticationContextProvider.GetAuthenticationContext();
        var accountSubHeadTypesEntity =
            await _applicationDbContext.AccountSubHeadTypes.FirstOrDefaultAsync(a =>
                a.Id == id
            );
        if (accountSubHeadTypesEntity != null)
        {
            accountSubHeadTypesEntity.IsActive = false;
            accountSubHeadTypesEntity.ModifiedDate = DateTime.UtcNow;
            accountSubHeadTypesEntity.ModifiedBy = authCtx.User?.Id;

            await UpdateAsync(accountSubHeadTypesEntity);
            return true;
        }
        return false;
    }

    #endregion
}
