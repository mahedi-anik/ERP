namespace InventoryManagement.Application.DTOs.Response;

public class CustomerCategoryResponse
{
    public string Id { get; set; }
    public string CategoryName { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
}
