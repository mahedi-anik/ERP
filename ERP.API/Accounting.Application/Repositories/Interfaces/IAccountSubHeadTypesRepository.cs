using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Accounting;

namespace Accounting.Application.Repositories.Interfaces;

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
    Task<bool> DeleteAccountSubHeadTypes(string id);
}
