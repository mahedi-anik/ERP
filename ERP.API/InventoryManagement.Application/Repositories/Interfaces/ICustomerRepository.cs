using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.CRM;

namespace InventoryManagement.Application.Repositories.Interfaces;

public interface ICustomerRepository : IBaseRepository<Customer>
{
    Task<Customer> CreateCustomer(Customer customer);
    Task<(long Count, Customer[] customers)> GetCustomers(
        string searchTerm,
        int pageIndex,
        int pageSize
    );
    Task<Customer> UpdateCustomer(Customer customer);
    Task<bool> BeAnExistingCustomer(string branchId, string customerName);
}
