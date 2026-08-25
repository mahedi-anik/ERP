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

public class JVRepository(
    ApplicationDbContext context,
    IAuthenticationContextProvider authenticationContext,
    ApplicationDbContext ApplicationDbContext,
    ITransactionHeadRepository transactionHeadRepository
) : BaseRepository<FASTransaction>(context), IJVRepository
{
    #region Fields

    private readonly ApplicationDbContext _applicationDbContext = ApplicationDbContext;

    #endregion

    #region Methods

    public async Task AddOrUpdateJVTransactions(List<FASTransaction> transactions)
    {
        var authCtx = authenticationContext.GetAuthenticationContext();
        foreach (var jvtransaction in transactions)
        {
            if (string.IsNullOrEmpty(jvtransaction.Id))
            {
                jvtransaction.Id = Guid.NewGuid().ToString();
                //jvtransaction.VoucherType = voucherType.JV;
            }

            var existingTransaction = await FindAsync(jvtransaction.Id);
            if (existingTransaction != null)
            {
                jvtransaction.ModifiedBy = authCtx.User.Id;
                jvtransaction.ModifiedDate = DateTime.Now;
                await UpdateAsync(jvtransaction);
            }
            else
            {
                jvtransaction.CreatedBy = authCtx.User.Id;
                await InsertAsync(jvtransaction);
            }
        }
        await _applicationDbContext.SaveChangesAsync();
    }

    public async Task<(long Count, FASTransaction[] transactions)> GetJVTransactions(
        string searchTerm,
        int pageIndex,
        int pageSize,
        string sortField,
        string sortOrder
    )
    {
        //Expression<Func<Transaction, bool>> filter = null;
        Expression<Func<FASTransaction, bool>> filter = x => x.VoucherType == VoucherType.JV;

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

    public async Task<(long Count, FASTransaction[] transactions)> GetJVTransactionsByVoucherNo(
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

    public async Task<bool> DeleteJVVoucher(string voucherNo)
    {
        var authCtx = authenticationContext.GetAuthenticationContext();
        var transactions = await _dbSet.Where(x => x.VoucherNo == voucherNo && x.VoucherType == VoucherType.JV).ToListAsync();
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
