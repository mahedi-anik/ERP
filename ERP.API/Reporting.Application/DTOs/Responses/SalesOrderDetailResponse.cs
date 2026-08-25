namespace Reporting.Application.DTOs.Responses;

public class SalesOrderDetailResponse
{
    public DateTime OrderDate { get; set; }
    public string InvoiceNo { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string BranchName { get; set; } = string.Empty;
    public string WarehouseName { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string SalesmanName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal UnitVAT { get; set; }
    public decimal TotalVAT { get; set; }
    public decimal Discount { get; set; }
    public decimal TotalDiscount { get; set; }
}
