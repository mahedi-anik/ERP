namespace InventoryManagement.Application.DTOs.Response;

public class DesignationResponse
{
    public string Id { get; set; }
    public string? DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public string? DesignationName { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; }
}
