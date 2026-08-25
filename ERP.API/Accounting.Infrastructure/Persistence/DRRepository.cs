using System.Linq.Expressions;
using Accounting.Application.Repositories.Interfaces;
using Application.DataModel.Context;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.Accounting;
using Base.Domain.Enums;
using Base.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Infrastructure.Persistence;

public class DRRepository(
    ApplicationDbContext context,
    IAuthenticationContextProvider authenticationContext,
    ApplicationDbContext ApplicationDbContext
) : BaseRepository<FASTransaction>(context), IDRRepository
{
    #region Fields

    private readonly ApplicationDbContext _applicationDbContext = ApplicationDbContext;

    #endregion

    #region Methods

    public async Task AddOrUpdateDRTransactions(List<FASTransaction> transactions)
    {
        var authCtx = authenticationContext.GetAuthenticationContext();
        foreach (var drtransaction in transactions)
        {
            if (string.IsNullOrEmpty(drtransaction.Id))
            {
                drtransaction.Id = Guid.NewGuid().ToString();
                //drtransaction.VoucherType = voucherType.DR;
                //drtransaction.CR = 0;
            }

            var existingTransaction = await FindAsync(drtransaction.Id);
            if (existingTransaction != null)
            {
                drtransaction.ModifiedBy = authCtx.User.Id;
                drtransaction.ModifiedDate = DateTime.Now;
                //drtransaction.VoucherType = voucherType.DR;
                //drtransaction.CR = 0;
                await UpdateAsync(drtransaction);
            }
            else
            {
                drtransaction.CreatedBy = authCtx.User.Id;
                await InsertAsync(drtransaction);
            }
        }
        await _applicationDbContext.SaveChangesAsync();
    }

    public async Task<(long Count, FASTransaction[] transactions)> GetDRTransactions(
        string searchTerm,
        int pageIndex,
        int pageSize,
        string sortField,
        string sortOrder
    )
    {
        //Expression<Func<Transaction, bool>> filter = null;
        Expression<Func<FASTransaction, bool>> filter = x => x.VoucherType == VoucherType.DR;

        if (!searchTerm.IsNullOrBlank())
        {
            filter = x =>
                x.TransactionHead.TransactionHeadName.ToLower().Contains(searchTerm.ToLower());
        }

        var count = await CountAsync(filter);
        var dbset = _dbSet
            .Include(x => x.TransactionHead)
            .Include(x => x.PaymentTransaction)
            .OrderByDescending(x => x.TransactionDate)
            .AsQueryable();
        var transactions = await FilterAsync(
            predicate: filter,
            pageIndex: pageIndex,
            pageSize: pageSize,
            sortField: sortField,
            sortOrder: sortOrder,
            dbset: dbset
        );

        return (
            count,
            transactions is not null ? transactions.ToArray() : Array.Empty<FASTransaction>()
        );
    }

    public async Task<(long Count, FASTransaction[] transactions)> GetDRTransactionsByVoucherNo(
        string VoucherNo,
        VoucherType voucherType
    )
    {
        Expression<Func<FASTransaction, bool>> filter = f =>
            f.VoucherNo == VoucherNo && f.VoucherType == voucherType;

        var count = await CountAsync(filter);

        var dbset = _dbSet
            .Include(x => x.TransactionHead)
            .Include(x => x.PaymentTransaction)
            .AsQueryable();

        var transaction = await FilterAsync(predicate: filter, dbset: dbset);

        return (
            count,
            transaction is not null ? transaction.ToArray() : Array.Empty<FASTransaction>()
        );
    }

    public async Task<bool> DeleteDRVoucher(string voucherNo)
    {
        var authCtx = authenticationContext.GetAuthenticationContext();
        var transactions = await _dbSet.Where(x => x.VoucherNo == voucherNo && x.VoucherType == VoucherType.DR).ToListAsync();
        if (transactions.Any())
        {
            foreach (var item in transactions)
            {
                item.IsActive = false;
                item.ModifiedDate = DateTime.UtcNow;
                item.ModifiedBy = authCtx.User?.Id;
                await UpdateAsync(item);
            }
            await _applicationDbContext.SaveChangesAsync();
            return true;
        }
        return false;
    }

    #endregion
}
