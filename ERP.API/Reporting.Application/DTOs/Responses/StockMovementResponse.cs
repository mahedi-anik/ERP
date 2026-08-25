namespace Reporting.Application.DTOs.Responses;

public class StockMovementResponse
{
    public DateTime MovementDate { get; set; }
    public string DocumentNo { get; set; } = string.Empty;
    public string MovementType { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalAmount { get; set; }
    public string Reference { get; set; } = string.Empty;
}
