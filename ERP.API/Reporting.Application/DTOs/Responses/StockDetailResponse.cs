namespace Reporting.Application.DTOs.Responses;

public class StockDetailResponse
{
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int TotalPurchased { get; set; }
    public int TotalSold { get; set; }
    public int TotalReturned { get; set; }
    public int AvailableStock { get; set; }
    public decimal AverageUnitPrice { get; set; }
    public decimal TotalValue { get; set; }
}