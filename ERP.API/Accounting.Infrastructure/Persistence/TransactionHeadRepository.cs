using System.Linq.Expressions;
using Accounting.Application.Repositories.Interfaces;
using Application.DataModel.Context;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Utilities;
using Base.Domain.Entities.Accounting;
using Base.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Infrastructure.Persistence;

public class TransactionHeadRepository(
    ApplicationDbContext dbContext,
    IAuthenticationContextProvider authenticationContextProvider,
    ApplicationDbContext ApplicationDbContext
) : BaseRepository<TransactionHead>(dbContext), ITransactionHeadRepository
{
    #region Fields
    private readonly IAuthenticationContextProvider _authenticationContextProvider =
        authenticationContextProvider;
    private readonly ApplicationDbContext _applicationDbContext = ApplicationDbContext;

    #endregion
    #region Ctor
    #endregion

    #region Methods
    public async Task<bool> BeAnExistingTransactionHead(
        string accountHeadTypeId,
        string accountSubHeadTypeId,
        string transactionHeadName
    )
    {
        return await _applicationDbContext.TransactionHeads.AnyAsync(x =>
            x.AccountHeadTypeId == accountHeadTypeId
            && x.AccountSubHeadTypeId == accountSubHeadTypeId
            && x.TransactionHeadName == transactionHeadName
        );
    }

    public async Task<TransactionHead> CreateTransactionHead(TransactionHead transactionHead)
    {
        var authCtx = _authenticationContextProvider.GetAuthenticationContext();
        var transactionHeadEntity = new TransactionHead
        {
            SequenceId = transactionHead.SequenceId,
            AccountHeadTypeId = transactionHead.AccountHeadTypeId,
            AccountSubHeadTypeId = transactionHead.AccountSubHeadTypeId,
            TransactionHeadName = transactionHead.TransactionHeadName,
            IsActive = transactionHead.IsActive,
            CreatedBy = authCtx.User.Id,
            CreatedDate = DateTime.UtcNow,
        };
        await InsertAsync(transactionHeadEntity);
        return transactionHead;
    }

    public async Task<(long Count, TransactionHead[] transactionHeads)> GetTransactionHeads(
        string searchTerm,
        int pageIndex,
        int pageSize
    )
    {
        Expression<Func<TransactionHead, bool>> filter = null;

        if (!searchTerm.IsNullOrBlank())
        {
            searchTerm
                .Split(',')
                .ToList()
                .ForEach(term =>
                {
                    filter = filter.Or(x =>
                        x.TransactionHeadName.ToLower().Contains(term.ToLower())
                    );
                });
        }

        var count = await CountAsync(filter);

        var dbset = _dbSet
            .Include(i => i.AccountHeadTypes)
            .Include(i => i.AccountSubHeadTypes)
            .AsQueryable();

        var transactionHead = await FilterAsync(
            predicate: filter,
            pageIndex: pageIndex,
            pageSize: pageSize,
            dbset: dbset
        );

        return (
            count,
            transactionHead is not null ? transactionHead.ToArray() : Array.Empty<TransactionHead>()
        );
    }

    public async Task<(
        long Count,
        TransactionHead[] transactionHeads
    )> GetTransactionHeadsByAccountsHeadSubHead(
        string accountHeadTypeId,
        string accountSubHeadTypeId
    )
    {
        Expression<Func<TransactionHead, bool>> filter = f =>
            f.AccountHeadTypeId == accountHeadTypeId
            && f.AccountSubHeadTypeId == accountSubHeadTypeId;

        var count = await CountAsync(filter);

        var transactionHeads = await FilterAsync(filter);

        return (
            count,
            transactionHeads is not null
                ? transactionHeads.ToArray()
                : Array.Empty<TransactionHead>()
        );
    }

    public async Task<bool> IsSequenceIdExisting(int? sequenceId)
    {
        return await _applicationDbContext.TransactionHeads.AnyAsync(x =>
            x.SequenceId == sequenceId
        );
    }

    public async Task<TransactionHead> UpdateTransactionHead(TransactionHead transactionHead)
    {
        var authCtx = _authenticationContextProvider.GetAuthenticationContext();
        var transactionHeadEntity =
            await _applicationDbContext.TransactionHeads.FirstOrDefaultAsync(a =>
                a.Id == transactionHead.Id
            );
        if (transactionHeadEntity != null)
        {
            transactionHeadEntity.SequenceId = transactionHead.SequenceId;
            transactionHeadEntity.AccountHeadTypeId = transactionHead.AccountHeadTypeId;
            transactionHeadEntity.AccountSubHeadTypeId = transactionHead.AccountSubHeadTypeId;
            transactionHeadEntity.TransactionHeadName = transactionHead.TransactionHeadName;
            transactionHeadEntity.IsActive = transactionHead.IsActive;
            transactionHeadEntity.ModifiedDate = DateTime.UtcNow;
            transactionHeadEntity.ModifiedBy = authCtx.User?.Id;

            await UpdateAsync(transactionHeadEntity);
            return transactionHeadEntity;
        }
        return null;
    }

    public async Task<bool> DeleteTransactionHead(string id)
    {
        var authCtx = _authenticationContextProvider.GetAuthenticationContext();
        var transactionHeadEntity =
            await _applicationDbContext.TransactionHeads.FirstOrDefaultAsync(a =>
                a.Id == id
            );
        if (transactionHeadEntity != null)
        {
            transactionHeadEntity.IsActive = false;
            transactionHeadEntity.ModifiedDate = DateTime.UtcNow;
            transactionHeadEntity.ModifiedBy = authCtx.User?.Id;

            await UpdateAsync(transactionHeadEntity);
            return true;
        }
        return false;
    }
}
    #endregion
