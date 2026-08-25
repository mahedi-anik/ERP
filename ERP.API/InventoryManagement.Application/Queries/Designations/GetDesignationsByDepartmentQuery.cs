using Base.Application.DTOs.Requests;
using InventoryManagement.Application.DTOs.Response;

namespace InventoryManagement.Application.Queries.Designations;

public class GetDesignationsByDepartmentQuery
    : QueryRequestBase<DesignationResponse>
{
    public string DepartmentId { get; set; }
}
