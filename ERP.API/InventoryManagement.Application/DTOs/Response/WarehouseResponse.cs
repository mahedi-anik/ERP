namespace InventoryManagement.Application.DTOs.Response;

public class WarehouseResponse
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
