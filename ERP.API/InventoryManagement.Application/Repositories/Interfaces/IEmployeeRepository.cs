using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.HRM;

namespace InventoryManagement.Application.Repositories.Interfaces;

public interface IEmployeeRepository : IBaseRepository<Employee>
{
    Task<Employee> CreateEmployee(Employee employee);
    Task<(long Count, Employee[] employees)> GetEmployees(
        string searchTerm,
        int pageIndex,
        int pageSize
    );
    Task<Employee> UpdateEmployee(Employee employee);
    Task<bool> BeAnExistingEmployee(string branchId, string employeeName);
}
