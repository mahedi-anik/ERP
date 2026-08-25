using System.Linq.Expressions;
using Accounting.Application.Repositories.Interfaces;
using Application.DataModel.Context;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.Accounting;
using Base.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Infrastructure.Persistence;

public class AccountHeadTypesRepository(
    ApplicationDbContext dbContext,
    IAuthenticationContextProvider authenticationContextProvider
) : BaseRepository<AccountHeadTypes>(dbContext), IAccountHeadTypesRepository
{
    #region Fields

    private readonly IAuthenticationContextProvider _authenticationContextProvider =
        authenticationContextProvider;

    #endregion
    #region Ctor
    #endregion

    #region Methods
    public async Task<bool> BeAnExistingAccountHeadTypes(string claimAccountHeadTypes)
    {
        return await _dbContext.AccountHeadTypes.AnyAsync(x =>
            x.AccountHeadTypeName == claimAccountHeadTypes
        );
    }

    public async Task<AccountHeadTypes> CreateAccountHeadTypes(AccountHeadTypes accountHeadTypes)
    {
        var authCtx = _authenticationContextProvider.GetAuthenticationContext();
        var accountHeadTypesEntity = new AccountHeadTypes
        {
            SequenceId = accountHeadTypes.SequenceId,
            AccountHeadTypeName = accountHeadTypes.AccountHeadTypeName,
            IsActive = accountHeadTypes.IsActive,
            CreatedBy = authCtx.User.Id,
            CreatedDate = DateTime.UtcNow,
        };
        await InsertAsync(accountHeadTypesEntity);
        return accountHeadTypes;
    }

    public async Task<(long Count, AccountHeadTypes[] accountHeadTypes)> GetAccountHeadTypes(
        string searchTerm,
        int pageIndex,
        int pageSize
    )
    {
        Expression<Func<AccountHeadTypes, bool>> filter = null;

        if (!searchTerm.IsNullOrBlank())
        {
            filter = x => x.AccountHeadTypeName.ToLower().Contains(searchTerm.ToLower());
        }

        var count = await CountAsync(filter);

        var accountHeadTypes = await FilterAsync(
            predicate: filter,
            pageIndex: pageIndex,
            pageSize: pageSize
        );

        return (
            count,
            accountHeadTypes is not null
                ? accountHeadTypes.ToArray()
                : Array.Empty<AccountHeadTypes>()
        );
    }

    public async Task<bool> IsSequenceIdExisting(int? sequenceId)
    {
        return await _dbContext.AccountHeadTypes.AnyAsync(x => x.SequenceId == sequenceId);
    }

    public async Task<AccountHeadTypes> UpdateAccountHeadTypes(AccountHeadTypes accountHeadTypes)
    {
        var authCtx = _authenticationContextProvider.GetAuthenticationContext();
        var accountHeadTypesEntity = await _dbContext.AccountHeadTypes.FirstOrDefaultAsync(a =>
            a.Id == accountHeadTypes.Id
        );
        if (accountHeadTypesEntity != null)
        {
            accountHeadTypesEntity.SequenceId = accountHeadTypes.SequenceId;
            accountHeadTypesEntity.AccountHeadTypeName = accountHeadTypes.AccountHeadTypeName;
            accountHeadTypesEntity.IsActive = accountHeadTypes.IsActive;
            accountHeadTypesEntity.ModifiedDate = DateTime.UtcNow;
            accountHeadTypesEntity.ModifiedBy = authCtx.User?.Id;

            await UpdateAsync(accountHeadTypesEntity);
            return accountHeadTypesEntity;
        }
        return null;
    }

    public async Task<bool> DeleteAccountHeadTypes(string id)
    {
        var authCtx = _authenticationContextProvider.GetAuthenticationContext();
        var accountHeadTypesEntity = await _dbContext.AccountHeadTypes.FirstOrDefaultAsync(a =>
            a.Id == id
        );
        if (accountHeadTypesEntity != null)
        {
            accountHeadTypesEntity.IsActive = false;
            accountHeadTypesEntity.ModifiedDate = DateTime.UtcNow;
            accountHeadTypesEntity.ModifiedBy = authCtx.User?.Id;

            await UpdateAsync(accountHeadTypesEntity);
            return true;
        }
        return false;
    }
    #endregion
}
