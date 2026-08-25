using Base.Domain.Entities.Accounting;
using Base.Domain.Enums;
using Base.Application.Repositories.Interfaces;

namespace Accounting.Application.Repositories.Interfaces;

public interface IJVRepository : IBaseRepository<FASTransaction>
{
    Task<(long Count, FASTransaction[] transactions)> GetJVTransactions(
        string searchTerm,
        int pageIndex,
        int pageSize,
        string sortField,
        string sortOrder
    );
    Task<(long Count, FASTransaction[] transactions)> GetJVTransactionsByVoucherNo(
        string VoucherNo,
        VoucherType voucherType
    );
    Task AddOrUpdateJVTransactions(List<FASTransaction> transactions);
    Task<bool> DeleteJVVoucher(string voucherNo);
}
