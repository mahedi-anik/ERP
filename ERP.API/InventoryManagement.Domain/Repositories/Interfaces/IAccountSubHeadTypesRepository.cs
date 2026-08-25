using Base.Domain.Entities.MasterData;
using Base.Application.Repositories.Interfaces;

namespace InventoryManagement.Domain.Repositories.Interfaces;

public interface IAccountSubHeadTypesRepository : IBaseRepository<AccountSubHeadTypes>
{
    Task<AccountSubHeadTypes> CreateAccountSubHeadTypes(AccountSubHeadTypes accountSubHeadTypes);
    Task<(long Count, AccountSubHeadTypes[] accountSubHeadTypes)> GetAccountSubHeadTypes(
        string searchTerm,
        int pageIndex,
        int pageSize
    );
    Task<AccountSubHeadTypes> UpdateAccountSubHeadTypes(AccountSubHeadTypes accountSubHeadTypes);
    Task<bool> BeAnExistingAccountSubHeadTypes(
        string? accountHeadTypeId,
        string accountSubHeadTypeName
    );
    Task<(
        long Count,
        AccountSubHeadTypes[] accountSubHeadTypes
    )> GetAccountSubHeadTypesByAccountsHead(string accountHeadTypeId);
}
