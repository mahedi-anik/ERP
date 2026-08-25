using Base.Application.DTOs.Responses;
using InventoryManagement.Application.DTOs.Response;
using MediatR;

namespace InventoryManagement.Application.Queries.Departments;

public class GetDepartmentQuery : IRequest<QueryRecordResponse<DepartmentResponse>>
{
    public string Id { get; set; }
}
