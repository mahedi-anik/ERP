using Base.Domain.Entities.MasterData;
using Base.Application.Repositories.Interfaces;

namespace InventoryManagement.Domain.Repositories.Interfaces;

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
}
