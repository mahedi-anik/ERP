using Base.Application.DTOs.Requests;
using InventoryManagement.Application.DTOs.Response;

namespace InventoryManagement.Application.Queries.Employees;

public class GetEmployeesQuery : GenericDetailsPaginatedQueryBase<EmployeeResponse>
{
    public string SearchTerm { get; set; } = string.Empty;
}
