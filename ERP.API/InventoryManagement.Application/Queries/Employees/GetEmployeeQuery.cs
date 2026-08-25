using Base.Application.DTOs.Responses;
using InventoryManagement.Application.DTOs.Response;
using MediatR;

namespace InventoryManagement.Application.Queries.Employees;

public class GetEmployeeQuery : IRequest<QueryRecordResponse<EmployeeResponse>>
{
    public string Id { get; set; }
}
