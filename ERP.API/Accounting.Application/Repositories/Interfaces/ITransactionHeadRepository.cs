using Base.Domain.Entities.Accounting;
using Base.Application.Repositories.Interfaces;

namespace Accounting.Application.Repositories.Interfaces;

public interface ITransactionHeadRepository : IBaseRepository<TransactionHead>
{
    Task<(long Count, TransactionHead[] transactionHeads)> GetTransactionHeads(
        string searchTerm,
        int pageIndex,
        int pageSize
    );
    Task<TransactionHead> CreateTransactionHead(TransactionHead transactionHead);
    Task<TransactionHead> UpdateTransactionHead(TransactionHead transactionHead);
    Task<bool> BeAnExistingTransactionHead(
        string accountHeadTypeId,
        string accountSubHeadTypeId,
        string transactionHeadName
    );
    Task<bool> IsSequenceIdExisting(int? sequenceId);
    Task<(long Count, TransactionHead[] transactionHeads)> GetTransactionHeadsByAccountsHeadSubHead(
        string accountHeadTypeId,
        string accountSubHeadTypeId
    );
    Task<bool> DeleteTransactionHead(string id);
}
