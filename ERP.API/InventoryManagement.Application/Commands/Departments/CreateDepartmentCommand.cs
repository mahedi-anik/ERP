using Base.Application.DTOs.Responses;
using MediatR;

namespace InventoryManagement.Application.Commands.Departments;

public class CreateDepartmentCommand : IRequest<ServiceResponse>
{
    public string? DepartmentName { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; }
}
