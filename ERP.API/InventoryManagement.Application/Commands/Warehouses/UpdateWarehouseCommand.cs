using Base.Application.DTOs.Responses;
using MediatR;

namespace InventoryManagement.Application.Commands.Warehouses;

public class UpdateWarehouseCommand : IRequest<ServiceResponse>
{
    public string Id { get; set; }
    public string? BranchId { get; set; }
    public string? BranchName { get; set; }
    public string? WarehouseName { get; set; }
    public string? Location { get; set; }
    public string? ManagerName { get; set; }
    public string? ContactNumber { get; set; }
    public bool IsActive { get; set; }
}
