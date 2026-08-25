namespace Reporting.Application.DTOs.Responses;

public class ProfitMarginResponse
{
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string BrandName { get; set; } = string.Empty;
    public int TotalQuantitySold { get; set; }
    public decimal AverageSellingPrice { get; set; }
    public decimal AveragePurchaseCost { get; set; }
    public decimal TotalSalesValue { get; set; }
    public decimal TotalCost { get; set; }
    public decimal GrossProfit { get; set; }
    public decimal TotalDiscount { get; set; }
    public decimal NetProfit { get; set; }
    public decimal ProfitMarginPercentage { get; set; }
    public decimal NetMarginPercentage { get; set; }
}
