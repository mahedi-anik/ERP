using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Accounting;

namespace Accounting.Application.Repositories.Interfaces;

public interface IAccountHeadTypesRepository : IBaseRepository<AccountHeadTypes>
{
    Task<AccountHeadTypes> CreateAccountHeadTypes(AccountHeadTypes accountHeadTypes);
    Task<(long Count, AccountHeadTypes[] accountHeadTypes)> GetAccountHeadTypes(
        string searchTerm,
        int pageIndex,
        int pageSize
    );
    Task<AccountHeadTypes> UpdateAccountHeadTypes(AccountHeadTypes accountHeadTypes);
    Task<bool> BeAnExistingAccountHeadTypes(string claimAccountHeadTypes);
    Task<bool> IsSequenceIdExisting(int? sequenceId);
    Task<bool> DeleteAccountHeadTypes(string id);
}
