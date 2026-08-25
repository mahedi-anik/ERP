using Base.Domain.Entities.MasterData;
using Base.Application.Repositories.Interfaces;

namespace InventoryManagement.Domain.Repositories.Interfaces;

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
}
