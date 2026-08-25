namespace InventoryManagement.Application.DTOs.Response;

public class DepartmentResponse
{
    public string Id { get; set; }
    public string? DepartmentName { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; }
}
