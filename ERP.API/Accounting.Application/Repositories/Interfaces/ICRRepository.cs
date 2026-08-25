using Base.Domain.Entities.Accounting;
using Base.Domain.Enums;
using Base.Application.Repositories.Interfaces;

namespace Accounting.Application.Repositories.Interfaces;

public interface ICRRepository : IBaseRepository<Voucher>
{
    Task<(long Count, Voucher[] transactions)> GetCRTransactions(
        string searchTerm,
        int pageIndex,
        int pageSize,
        string sortField,
        string sortOrder
    );

    Task<(long Count, Voucher[] transactions)> GetCRTransactionsByVoucherNo(
        string VoucherNo,
        VoucherType voucherType
    );
    Task<bool> DeleteCRVoucher(string id);
}
