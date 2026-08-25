using Base.Application.DTOs.Requests;
using InventoryManagement.Application.DTOs.Response;

namespace InventoryManagement.Application.Queries.Departments;

public class GetDepartmentsQuery : GenericDetailsPaginatedQueryBase<DepartmentResponse>
{
    public string SearchTerm { get; set; } = string.Empty;
}
