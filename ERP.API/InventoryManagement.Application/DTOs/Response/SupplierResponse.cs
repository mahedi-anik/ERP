namespace InventoryManagement.Application.DTOs.Response;

public class SupplierResponse
{
    public string Id { get; set; }
    public string? BranchId { get; set; }
    public string? BranchName { get; set; }
    public string? TransactionHeadId { get; set; }
    public string? TransactionHeadName { get; set; }
    public string? SupplierName { get; set; }
    public string? Mobile { get; set; }
    public string? Email { get; set; }
    public string? ContactPersonName { get; set; }
    public string? ContactPersonMobile { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; }
}
