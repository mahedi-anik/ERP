using System.Linq.Expressions;
using Accounting.Application.Repositories.Interfaces;
using Application.DataModel.Context;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.Accounting;
using Base.Domain.Enums;
using Base.Infrastructure.Repositories;

namespace Accounting.Infrastructure.Persistence;

public class CRRepository(
    ApplicationDbContext context,
    IAuthenticationContextProvider authenticationContext,
    ApplicationDbContext ApplicationDbContext,
    ITransactionHeadRepository transactionHeadRepository
) : BaseRepository<Voucher>(context), ICRRepository
{
    #region Fields

    private readonly ApplicationDbContext _applicationDbContext = ApplicationDbContext;

    #endregion

    #region Methods

    public async Task<(long Count, Voucher[] transactions)> GetCRTransactions(
        string searchTerm,
        int pageIndex,
        int pageSize,
        string sortField,
        string sortOrder
    )
    {
        //Expression<Func<Transaction, bool>> filter = null;
        Expression<Func<Voucher, bool>> filter = x => x.VoucherType == VoucherType.CR;

        if (!searchTerm.IsNullOrBlank())
        {
            filter = x => x.VoucherNo.ToLower().Contains(searchTerm.ToLower());
        }

        var count = await CountAsync(filter);

        var dbset = _dbSet
            //.Include(x => x.TransactionHead)
            //.Include(x => x.StudentTransaction)
            .OrderByDescending(x => x.Date)
            .AsQueryable();

        var transactions = await FilterAsync(
            predicate: filter,
            pageIndex: pageIndex,
            pageSize: pageSize,
            sortField: sortField,
            sortOrder: sortOrder,
            dbset: dbset
        );

        return (count, transactions is not null ? transactions.ToArray() : []);
    }

    public async Task<(long Count, Voucher[] transactions)> GetCRTransactionsByVoucherNo(
        string VoucherNo,
        VoucherType voucherType
    )
    {
        Expression<Func<Voucher, bool>> filter = f =>
            f.VoucherNo == VoucherNo && f.VoucherType == voucherType;

        var count = await CountAsync(filter);

        var dbset = _dbSet
        //.Include(x => x.TransactionHead)
        //.Include(x => x.StudentTransaction)
        .AsQueryable();

        var transaction = await FilterAsync(predicate: filter, dbset: dbset);

        return (count, transaction is not null ? [.. transaction] : []);
    }

    public async Task<bool> DeleteCRVoucher(string id)
    {
        var authCtx = authenticationContext.GetAuthenticationContext();
        var voucher = await _applicationDbContext.Vouchers.FindAsync(id);
        if (voucher != null)
        {
            voucher.IsActive = false;
            voucher.ModifiedDate = DateTime.UtcNow;
            voucher.ModifiedBy = authCtx.User?.Id;
            await UpdateAsync(voucher);
            return true;
        }
        return false;
    }

    #endregion
}
