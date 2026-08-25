using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.HRM;

namespace InventoryManagement.Application.Repositories.Interfaces;

public interface IDepartmentRepository : IBaseRepository<Department>
{
    Task<Department> CreateDepartment(Department department);
    Task<(long Count, Department[] departments)> GetDepartments(
        string searchTerm,
        int pageIndex,
        int pageSize
    );
    Task<Department> UpdateDepartment(Department department);
    Task<bool> BeAnExistingDepartment(string departmentName);
}
