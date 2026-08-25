namespace InventoryManagement.Application.DTOs.Response;

public class ProductBrandResponse
{
    public string Id { get; set; }
    public int? SequenceId { get; set; }
    public string? BrandName { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
}
