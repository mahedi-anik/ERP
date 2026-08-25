namespace InventoryManagement.Application.DTOs.Response;

public class PurchaseOrderDetailResponse
{
    public string Id { get; set; }
    public string? PurchaseOrderId { get; set; }
    public string ProductId { get; set; }
    public string? ProductName { get; set; }
    public int Quantity { get; set; }
    public decimal? UnitPrice { get; set; }
    public decimal? TotalPrice { get; set; }
    public decimal? UnitVAT { get; set; }
    public decimal? TotalVAT { get; set; }
}
