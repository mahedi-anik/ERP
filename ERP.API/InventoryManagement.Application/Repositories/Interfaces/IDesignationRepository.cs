using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.HRM;

namespace InventoryManagement.Application.Repositories.Interfaces;

public interface IDesignationRepository : IBaseRepository<Designation>
{
    Task<Designation> CreateDesignation(Designation designation);
    Task<(long Count, Designation[] designations)> GetDesignations(
        string searchTerm,
        int pageIndex,
        int pageSize
    );
    Task<Designation> UpdateDesignation(Designation designation);
    Task<bool> BeAnExistingDesignation(string designationName);
    Task<(long Count, Designation[] designations)> GetDesignationsByDepartment(string departmentId);
}
