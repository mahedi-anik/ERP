namespace Reporting.Application.DTOs.Responses;

public class TopSellingProductResponse
{
    public int Rank { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string BrandName { get; set; } = string.Empty;
    public int TotalQuantitySold { get; set; }
    public decimal TotalSalesValue { get; set; }
    public decimal AverageUnitPrice { get; set; }
    public int OrderCount { get; set; }
    public decimal ContributionPercentage { get; set; }
}
