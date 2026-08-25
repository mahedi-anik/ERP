using Base.Application.DTOs.Responses;
using MediatR;

namespace InventoryManagement.Application.Commands.Designations;

public class CreateDesignationCommand : IRequest<ServiceResponse>
{
    public string? DepartmentId { get; set; }
    public string? DesignationName { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; }
}
