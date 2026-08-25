using static Reporting.Application.Services.ReportService;

namespace Reporting.Application.Services.Interface;

public interface IReportService
{
    byte[] GenerateReportAsync(ReportDataParam reportParam);

    byte[] GenerateDateWiseProductPurchaseReport(
        ReportDataParam reportParam,
        string rdlcFilePath);

    byte[] GenerateSupplierDateWiseProductPurchaseReport(
        ReportDataParam reportParam,
        string rdlcFilePath);

    byte[] GenerateProductDateWisePurchaseReport(
        ReportDataParam reportParam,
        string rdlcFilePath);

    byte[] GenerateDateWiseProductSalesReport(
        ReportDataParam reportParam,
        string rdlcFilePath);

    byte[] GenerateSupplierDateWiseProductSalesReport(
        ReportDataParam reportParam,
        string rdlcFilePath);

    byte[] GenerateProductDateWiseSalesReport(
        ReportDataParam reportParam,
        string rdlcFilePath);

    byte[] GenerateSalesmanDateWiseSalesReport(
        ReportDataParam reportParam,
        string rdlcFilePath);
    byte[] GenerateCustomerDateWiseSalesReport(
        ReportDataParam reportParam,
        string rdlcFilePath);
    byte[] GenerateAvailableStockReport(
        ReportDataParam reportParam,
        string rdlcFilePath);
    byte[] GenerateLowStockAlertReport(
        ReportDataParam reportParam,
        string rdlcFilePath);
    byte[] GenerateProfitMarginReport(
        ReportDataParam reportParam,
        string rdlcFilePath);
    byte[] GenerateStockMovementReport(
        ReportDataParam reportParam,
        string rdlcFilePath);
    byte[] GenerateSupplierWiseAvailableStockReport(
        ReportDataParam reportParam,
        string rdlcFilePath);
    byte[] GenerateTopSellingProductsReport(
        ReportDataParam reportParam,
        string rdlcFilePath);
    byte[] GenerateWarehouseWiseAvailableReport(
        ReportDataParam reportParam,
        string rdlcFilePath);
    byte[] GeneratePurchaseSalesComparisonReport(
        ReportDataParam reportParam,
        string rdlcFilePath);
    byte[] GeneratePurchaseOrderReport(
        ReportDataParam reportParam,
        string rdlcFilePath);
    byte[] GenerateSalesOrderReport(
        ReportDataParam reportParam,
        string rdlcFilePath);

}
