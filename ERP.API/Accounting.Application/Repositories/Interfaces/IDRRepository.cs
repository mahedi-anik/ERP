using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Accounting;
using Base.Domain.Enums;

namespace Accounting.Application.Repositories.Interfaces;

public interface IDRRepository : IBaseRepository<FASTransaction>
{
    Task<(long Count, FASTransaction[] transactions)> GetDRTransactions(
        string searchTerm,
        int pageIndex,
        int pageSize,
        string sortField,
        string sortOrder
    );
    Task<(long Count, FASTransaction[] transactions)> GetDRTransactionsByVoucherNo(
        string VoucherNo,
        VoucherType voucherType
    );
    Task AddOrUpdateDRTransactions(List<FASTransaction> transactions);
    Task<bool> DeleteDRVoucher(string voucherNo);
}
