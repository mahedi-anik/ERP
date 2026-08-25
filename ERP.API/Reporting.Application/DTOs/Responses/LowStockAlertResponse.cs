namespace Reporting.Application.DTOs.Responses;

public class LowStockAlertResponse
{
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public int CurrentStock { get; set; }
    public int MinimumThreshold { get; set; }
    public decimal AverageUnitPrice { get; set; }
    public decimal StockValue { get; set; }
    public string Status { get; set; } = string.Empty;
    public int RecommendedOrder { get; set; }
}