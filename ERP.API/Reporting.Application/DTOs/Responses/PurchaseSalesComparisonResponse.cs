namespace Reporting.Application.DTOs.Responses;

public class PurchaseSalesComparisonResponse
{
    public string Period { get; set; } = string.Empty;
    public int PurchaseQuantity { get; set; }
    public decimal PurchaseValue { get; set; }
    public int SalesQuantity { get; set; }
    public decimal SalesValue { get; set; }
    public int VarianceQuantity { get; set; }
    public decimal VarianceValue { get; set; }
}
