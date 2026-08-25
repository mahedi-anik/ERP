using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.CRM;

namespace InventoryManagement.Application.Repositories.Interfaces;

public interface ICustomerCategoryRepository : IBaseRepository<CustomerCategory>
{
    Task<CustomerCategory> CreateCustomerCategory(CustomerCategory customerCategory);
    Task<(long Count, CustomerCategory[] customerCategories)> GetCustomerCategories(
        string searchTerm,
        int pageIndex,
        int pageSize
    );
    Task<CustomerCategory> UpdateCustomerCategory(CustomerCategory customerCategory);
    Task<bool> BeAnExistingCustomerCategory(string categoryName);
}
