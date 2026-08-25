namespace InventoryManagement.Application.DTOs.Response;

public class PurchaseOrderResponse
{
    public string Id { get; set; }
    public string? BranchId { get; set; }
    public string? BranchName { get; set; }
    public string? ChallanNo { get; set; }
    public string SupplierId { get; set; }
    public string? SupplierName { get; set; }
    public string WarehouseId { get; set; }
    public string? WarehouseName { get; set; }
    public string? PurchaseType { get; set; }
    public string? LCNo { get; set; }
    public string? SupplierInvoiceNo { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string? TransactionVoucherId { get; set; }
    public DateTime? ExpectedArrivalDate { get; set; }
    public List<PurchaseOrderDetailResponse>? PurchaseOrderDetails { get; set; }
}
