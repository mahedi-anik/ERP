using Microsoft.AspNetCore.Hosting;
using Microsoft.Reporting.NETCore;
using Reporting.Application.Constants;
using Reporting.Application.Services.Interface;
using System.Data;
using System.Reflection;
using System.Text;
using static Reporting.Domain.Enums.Enums;

namespace Reporting.Application.Services;

public class ReportService() : IReportService
{
    private readonly IWebHostEnvironment _webHostEnvironment;

    public record ReportDataParam(
        string ReportName,
        ReportType ReportType,
        string? lang,
        Dictionary<string, string> ReportParameters,
        Dictionary<string, DataTable> DataSources
    );

    public byte[] GenerateReportAsync(ReportDataParam reportParam)
    {
        // Correct path: Reports folder inside Reporting.Application project
        string reportsFolder = Path.Combine(
            Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? "",
            "Reports"
        );

        string rdlcFilePath = Path.Combine(reportsFolder, $"{reportParam.ReportName}.rdlc");

        if (!File.Exists(rdlcFilePath))
        {
            throw new FileNotFoundException($"RDLC report not found at: {rdlcFilePath}");
        }

        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

        return reportParam.ReportName switch
        {
            "UserDetails" => GenerateUserDetailReportAsync(reportParam, rdlcFilePath),
            ReportConstant.DateWiseProductPurchaseReport => GenerateDateWiseProductPurchaseReport(
                reportParam,
                rdlcFilePath
            ),
            ReportConstant.SupplierDateWiseProductPurchaseReport => GenerateSupplierDateWiseProductPurchaseReport(
                reportParam,
                rdlcFilePath
            ),
            ReportConstant.ProductDateWisePurchaseReport => GenerateProductDateWisePurchaseReport(
                reportParam,
                rdlcFilePath
            ),
            ReportConstant.DateWiseProductSalesReport => GenerateDateWiseProductSalesReport(
                reportParam,
                rdlcFilePath
            ),
            ReportConstant.SupplierDateWiseProductSalesReport => GenerateSupplierDateWiseProductSalesReport(
                reportParam,
                rdlcFilePath
            ),
            ReportConstant.ProductDateWiseSalesReport => GenerateProductDateWiseSalesReport(
                reportParam,
                rdlcFilePath
            ),
            ReportConstant.SalesmanDateWiseProductSalesReport => GenerateSalesmanDateWiseSalesReport(
                reportParam,
                rdlcFilePath
            ),
            ReportConstant.CustomerDateWiseProductSalesReport => GenerateCustomerDateWiseSalesReport(
                reportParam,
                rdlcFilePath
            ),
            ReportConstant.AvailableStockReport => GenerateAvailableStockReport(
                reportParam,
                rdlcFilePath
            ),
            ReportConstant.LowStockAlertReport => GenerateLowStockAlertReport(
                reportParam,
                rdlcFilePath
            ),
            ReportConstant.ProfitMarginReport => GenerateProfitMarginReport(
                reportParam,
                rdlcFilePath
            ),
            ReportConstant.StockMovementReport => GenerateStockMovementReport(
                reportParam,
                rdlcFilePath
            ),
            ReportConstant.SupplierWiseAvailableStockReport => GenerateSupplierWiseAvailableStockReport(
                reportParam,
                rdlcFilePath
            ),
            ReportConstant.TopSellingProductsReport => GenerateTopSellingProductsReport(
                reportParam,
                rdlcFilePath
            ),
            ReportConstant.WarehouseWiseAvailableStockReport => GenerateWarehouseWiseAvailableReport(
                reportParam,
                rdlcFilePath
            ),
            ReportConstant.PurchaseSalesComparisonReport => GeneratePurchaseSalesComparisonReport(
                reportParam,
                rdlcFilePath
            ),
            ReportConstant.PurchaseOrderReport => GeneratePurchaseOrderReport(
                reportParam,
                rdlcFilePath
            ),
            ReportConstant.SalesOrderReport => GenerateSalesOrderReport(
                reportParam,
                rdlcFilePath
            ),
            _ => throw new NotImplementedException(
                $"Report '{reportParam.ReportName}' is not implemented."
            ),
        };
    }

    #region Purchase Report Methods
    public byte[] GenerateDateWiseProductPurchaseReport(
        ReportDataParam reportParam,
        string rdlcFilePath
    )
    {
        using var report = new LocalReport();

        // Load the .rdlc file
        using (var fileStream = File.OpenRead(rdlcFilePath))
        {
            report.LoadReportDefinition(fileStream);
        }

        // Add DataSources
        if (reportParam.DataSources?.Count > 0)
        {
            foreach (var ds in reportParam.DataSources)
            {
                report.DataSources.Add(new ReportDataSource(ds.Key, ds.Value));
            }
        }

        // Add Parameters correctly
        var parameters = new List<ReportParameter>();
        foreach (var p in reportParam.ReportParameters ?? [])
        {
            parameters.Add(new ReportParameter(p.Key, p.Value ?? string.Empty));
        }

        if (parameters.Count > 0)
        {
            report.SetParameters(parameters);
        }

        // Render
        string mimeType = string.Empty;
        string encoding = string.Empty;
        string fileNameExtension = string.Empty;
        Warning[] warnings = Array.Empty<Warning>();
        string[] streamIds = Array.Empty<string>();

        byte[] renderedBytes = report.Render(
            format: GetRenderFormat(reportParam.ReportType),
            deviceInfo: null,
            out mimeType,
            out encoding,
            out fileNameExtension,
            out streamIds,
            out warnings
        );

        return renderedBytes;
    }
    public byte[] GenerateSupplierDateWiseProductPurchaseReport(
        ReportDataParam reportParam,
        string rdlcFilePath
    )
    {
        using var report = new LocalReport();

        // Load the .rdlc file
        using (var fileStream = File.OpenRead(rdlcFilePath))
        {
            report.LoadReportDefinition(fileStream);
        }

        // Add DataSources
        if (reportParam.DataSources?.Count > 0)
        {
            foreach (var ds in reportParam.DataSources)
            {
                report.DataSources.Add(new ReportDataSource(ds.Key, ds.Value));
            }
        }

        // Add Parameters correctly
        var parameters = new List<ReportParameter>();
        foreach (var p in reportParam.ReportParameters ?? [])
        {
            parameters.Add(new ReportParameter(p.Key, p.Value ?? string.Empty));
        }

        if (parameters.Count > 0)
        {
            report.SetParameters(parameters);
        }

        // Render
        string mimeType = string.Empty;
        string encoding = string.Empty;
        string fileNameExtension = string.Empty;
        Warning[] warnings = Array.Empty<Warning>();
        string[] streamIds = Array.Empty<string>();

        byte[] renderedBytes = report.Render(
            format: GetRenderFormat(reportParam.ReportType),
            deviceInfo: null,
            out mimeType,
            out encoding,
            out fileNameExtension,
            out streamIds,
            out warnings
        );

        return renderedBytes;
    }

    public byte[] GenerateProductDateWisePurchaseReport(
        ReportDataParam reportParam,
        string rdlcFilePath
    )
    {
        using var report = new LocalReport();

        // Load the .rdlc file
        using (var fileStream = File.OpenRead(rdlcFilePath))
        {
            report.LoadReportDefinition(fileStream);
        }

        // Add DataSources
        if (reportParam.DataSources?.Count > 0)
        {
            foreach (var ds in reportParam.DataSources)
            {
                report.DataSources.Add(new ReportDataSource(ds.Key, ds.Value));
            }
        }

        // Add Parameters correctly
        var parameters = new List<ReportParameter>();
        foreach (var p in reportParam.ReportParameters ?? [])
        {
            parameters.Add(new ReportParameter(p.Key, p.Value ?? string.Empty));
        }

        if (parameters.Count > 0)
        {
            report.SetParameters(parameters);
        }

        // Render
        string mimeType = string.Empty;
        string encoding = string.Empty;
        string fileNameExtension = string.Empty;
        Warning[] warnings = Array.Empty<Warning>();
        string[] streamIds = Array.Empty<string>();

        byte[] renderedBytes = report.Render(
            format: GetRenderFormat(reportParam.ReportType),
            deviceInfo: null,
            out mimeType,
            out encoding,
            out fileNameExtension,
            out streamIds,
            out warnings
        );

        return renderedBytes;
    }

    public byte[] GeneratePurchaseOrderReport(
       ReportDataParam reportParam,
       string rdlcFilePath
   )
    {
        using var report = new LocalReport();

        // Load the .rdlc file
        using (var fileStream = File.OpenRead(rdlcFilePath))
        {
            report.LoadReportDefinition(fileStream);
        }

        // Add DataSources
        if (reportParam.DataSources?.Count > 0)
        {
            foreach (var ds in reportParam.DataSources)
            {
                report.DataSources.Add(new ReportDataSource(ds.Key, ds.Value));
            }
        }

        // Add Parameters correctly
        var parameters = new List<ReportParameter>();
        foreach (var p in reportParam.ReportParameters ?? [])
        {
            parameters.Add(new ReportParameter(p.Key, p.Value ?? string.Empty));
        }

        if (parameters.Count > 0)
        {
            report.SetParameters(parameters);
        }

        // Render
        string mimeType = string.Empty;
        string encoding = string.Empty;
        string fileNameExtension = string.Empty;
        Warning[] warnings = Array.Empty<Warning>();
        string[] streamIds = Array.Empty<string>();

        byte[] renderedBytes = report.Render(
            format: GetRenderFormat(reportParam.ReportType),
            deviceInfo: null,
            out mimeType,
            out encoding,
            out fileNameExtension,
            out streamIds,
            out warnings
        );

        return renderedBytes;
    }

    #endregion

    #region Sales Report Methods
    public byte[] GenerateDateWiseProductSalesReport(
        ReportDataParam reportParam,
        string rdlcFilePath
    )
    {
        using var report = new LocalReport();

        // Load the .rdlc file
        using (var fileStream = File.OpenRead(rdlcFilePath))
        {
            report.LoadReportDefinition(fileStream);
        }

        // Add DataSources
        if (reportParam.DataSources?.Count > 0)
        {
            foreach (var ds in reportParam.DataSources)
            {
                report.DataSources.Add(new ReportDataSource(ds.Key, ds.Value));
            }
        }

        // Add Parameters correctly
        var parameters = new List<ReportParameter>();
        foreach (var p in reportParam.ReportParameters ?? [])
        {
            parameters.Add(new ReportParameter(p.Key, p.Value ?? string.Empty));
        }

        if (parameters.Count > 0)
        {
            report.SetParameters(parameters);
        }

        // Render
        string mimeType = string.Empty;
        string encoding = string.Empty;
        string fileNameExtension = string.Empty;
        Warning[] warnings = Array.Empty<Warning>();
        string[] streamIds = Array.Empty<string>();

        byte[] renderedBytes = report.Render(
            format: GetRenderFormat(reportParam.ReportType),
            deviceInfo: null,
            out mimeType,
            out encoding,
            out fileNameExtension,
            out streamIds,
            out warnings
        );

        return renderedBytes;
    }
    public byte[] GenerateSupplierDateWiseProductSalesReport(
        ReportDataParam reportParam,
        string rdlcFilePath
    )
    {
        using var report = new LocalReport();

        // Load the .rdlc file
        using (var fileStream = File.OpenRead(rdlcFilePath))
        {
            report.LoadReportDefinition(fileStream);
        }

        // Add DataSources
        if (reportParam.DataSources?.Count > 0)
        {
            foreach (var ds in reportParam.DataSources)
            {
                report.DataSources.Add(new ReportDataSource(ds.Key, ds.Value));
            }
        }

        // Add Parameters correctly
        var parameters = new List<ReportParameter>();
        foreach (var p in reportParam.ReportParameters ?? [])
        {
            parameters.Add(new ReportParameter(p.Key, p.Value ?? string.Empty));
        }

        if (parameters.Count > 0)
        {
            report.SetParameters(parameters);
        }

        // Render
        string mimeType = string.Empty;
        string encoding = string.Empty;
        string fileNameExtension = string.Empty;
        Warning[] warnings = Array.Empty<Warning>();
        string[] streamIds = Array.Empty<string>();

        byte[] renderedBytes = report.Render(
            format: GetRenderFormat(reportParam.ReportType),
            deviceInfo: null,
            out mimeType,
            out encoding,
            out fileNameExtension,
            out streamIds,
            out warnings
        );

        return renderedBytes;
    }

    public byte[] GenerateProductDateWiseSalesReport(
        ReportDataParam reportParam,
        string rdlcFilePath
    )
    {
        using var report = new LocalReport();

        // Load the .rdlc file
        using (var fileStream = File.OpenRead(rdlcFilePath))
        {
            report.LoadReportDefinition(fileStream);
        }

        // Add DataSources
        if (reportParam.DataSources?.Count > 0)
        {
            foreach (var ds in reportParam.DataSources)
            {
                report.DataSources.Add(new ReportDataSource(ds.Key, ds.Value));
            }
        }

        // Add Parameters correctly
        var parameters = new List<ReportParameter>();
        foreach (var p in reportParam.ReportParameters ?? [])
        {
            parameters.Add(new ReportParameter(p.Key, p.Value ?? string.Empty));
        }

        if (parameters.Count > 0)
        {
            report.SetParameters(parameters);
        }

        // Render
        string mimeType = string.Empty;
        string encoding = string.Empty;
        string fileNameExtension = string.Empty;
        Warning[] warnings = Array.Empty<Warning>();
        string[] streamIds = Array.Empty<string>();

        byte[] renderedBytes = report.Render(
            format: GetRenderFormat(reportParam.ReportType),
            deviceInfo: null,
            out mimeType,
            out encoding,
            out fileNameExtension,
            out streamIds,
            out warnings
        );

        return renderedBytes;
    }
    public byte[] GenerateSalesmanDateWiseSalesReport(
        ReportDataParam reportParam,
        string rdlcFilePath
    )
    {
        using var report = new LocalReport();

        // Load the .rdlc file
        using (var fileStream = File.OpenRead(rdlcFilePath))
        {
            report.LoadReportDefinition(fileStream);
        }

        // Add DataSources
        if (reportParam.DataSources?.Count > 0)
        {
            foreach (var ds in reportParam.DataSources)
            {
                report.DataSources.Add(new ReportDataSource(ds.Key, ds.Value));
            }
        }

        // Add Parameters correctly
        var parameters = new List<ReportParameter>();
        foreach (var p in reportParam.ReportParameters ?? [])
        {
            parameters.Add(new ReportParameter(p.Key, p.Value ?? string.Empty));
        }

        if (parameters.Count > 0)
        {
            report.SetParameters(parameters);
        }

        // Render
        string mimeType = string.Empty;
        string encoding = string.Empty;
        string fileNameExtension = string.Empty;
        Warning[] warnings = Array.Empty<Warning>();
        string[] streamIds = Array.Empty<string>();

        byte[] renderedBytes = report.Render(
            format: GetRenderFormat(reportParam.ReportType),
            deviceInfo: null,
            out mimeType,
            out encoding,
            out fileNameExtension,
            out streamIds,
            out warnings
        );

        return renderedBytes;
    }
    public byte[] GenerateCustomerDateWiseSalesReport(
        ReportDataParam reportParam,
        string rdlcFilePath
    )
    {
        using var report = new LocalReport();

        // Load the .rdlc file
        using (var fileStream = File.OpenRead(rdlcFilePath))
        {
            report.LoadReportDefinition(fileStream);
        }

        // Add DataSources
        if (reportParam.DataSources?.Count > 0)
        {
            foreach (var ds in reportParam.DataSources)
            {
                report.DataSources.Add(new ReportDataSource(ds.Key, ds.Value));
            }
        }

        // Add Parameters correctly
        var parameters = new List<ReportParameter>();
        foreach (var p in reportParam.ReportParameters ?? [])
        {
            parameters.Add(new ReportParameter(p.Key, p.Value ?? string.Empty));
        }

        if (parameters.Count > 0)
        {
            report.SetParameters(parameters);
        }

        // Render
        string mimeType = string.Empty;
        string encoding = string.Empty;
        string fileNameExtension = string.Empty;
        Warning[] warnings = Array.Empty<Warning>();
        string[] streamIds = Array.Empty<string>();

        byte[] renderedBytes = report.Render(
            format: GetRenderFormat(reportParam.ReportType),
            deviceInfo: null,
            out mimeType,
            out encoding,
            out fileNameExtension,
            out streamIds,
            out warnings
        );

        return renderedBytes;
    }

    #endregion

    #region Sales Report Methods
    public byte[] GenerateAvailableStockReport(
        ReportDataParam reportParam,
        string rdlcFilePath
    )
    {
        using var report = new LocalReport();

        // Load the .rdlc file
        using (var fileStream = File.OpenRead(rdlcFilePath))
        {
            report.LoadReportDefinition(fileStream);
        }

        // Add DataSources
        if (reportParam.DataSources?.Count > 0)
        {
            foreach (var ds in reportParam.DataSources)
            {
                report.DataSources.Add(new ReportDataSource(ds.Key, ds.Value));
            }
        }

        // Add Parameters correctly
        var parameters = new List<ReportParameter>();
        foreach (var p in reportParam.ReportParameters ?? [])
        {
            parameters.Add(new ReportParameter(p.Key, p.Value ?? string.Empty));
        }

        if (parameters.Count > 0)
        {
            report.SetParameters(parameters);
        }

        // Render
        string mimeType = string.Empty;
        string encoding = string.Empty;
        string fileNameExtension = string.Empty;
        Warning[] warnings = Array.Empty<Warning>();
        string[] streamIds = Array.Empty<string>();

        byte[] renderedBytes = report.Render(
            format: GetRenderFormat(reportParam.ReportType),
            deviceInfo: null,
            out mimeType,
            out encoding,
            out fileNameExtension,
            out streamIds,
            out warnings
        );

        return renderedBytes;
    }
    public byte[] GenerateLowStockAlertReport(
        ReportDataParam reportParam,
        string rdlcFilePath
    )
    {
        using var report = new LocalReport();

        // Load the .rdlc file
        using (var fileStream = File.OpenRead(rdlcFilePath))
        {
            report.LoadReportDefinition(fileStream);
        }

        // Add DataSources
        if (reportParam.DataSources?.Count > 0)
        {
            foreach (var ds in reportParam.DataSources)
            {
                report.DataSources.Add(new ReportDataSource(ds.Key, ds.Value));
            }
        }

        // Add Parameters correctly
        var parameters = new List<ReportParameter>();
        foreach (var p in reportParam.ReportParameters ?? [])
        {
            parameters.Add(new ReportParameter(p.Key, p.Value ?? string.Empty));
        }

        if (parameters.Count > 0)
        {
            report.SetParameters(parameters);
        }

        // Render
        string mimeType = string.Empty;
        string encoding = string.Empty;
        string fileNameExtension = string.Empty;
        Warning[] warnings = Array.Empty<Warning>();
        string[] streamIds = Array.Empty<string>();

        byte[] renderedBytes = report.Render(
            format: GetRenderFormat(reportParam.ReportType),
            deviceInfo: null,
            out mimeType,
            out encoding,
            out fileNameExtension,
            out streamIds,
            out warnings
        );

        return renderedBytes;
    }

    public byte[] GenerateProfitMarginReport(
        ReportDataParam reportParam,
        string rdlcFilePath
    )
    {
        using var report = new LocalReport();

        // Load the .rdlc file
        using (var fileStream = File.OpenRead(rdlcFilePath))
        {
            report.LoadReportDefinition(fileStream);
        }

        // Add DataSources
        if (reportParam.DataSources?.Count > 0)
        {
            foreach (var ds in reportParam.DataSources)
            {
                report.DataSources.Add(new ReportDataSource(ds.Key, ds.Value));
            }
        }

        // Add Parameters correctly
        var parameters = new List<ReportParameter>();
        foreach (var p in reportParam.ReportParameters ?? [])
        {
            parameters.Add(new ReportParameter(p.Key, p.Value ?? string.Empty));
        }

        if (parameters.Count > 0)
        {
            report.SetParameters(parameters);
        }

        // Render
        string mimeType = string.Empty;
        string encoding = string.Empty;
        string fileNameExtension = string.Empty;
        Warning[] warnings = Array.Empty<Warning>();
        string[] streamIds = Array.Empty<string>();

        byte[] renderedBytes = report.Render(
            format: GetRenderFormat(reportParam.ReportType),
            deviceInfo: null,
            out mimeType,
            out encoding,
            out fileNameExtension,
            out streamIds,
            out warnings
        );

        return renderedBytes;
    }
    public byte[] GenerateStockMovementReport(
        ReportDataParam reportParam,
        string rdlcFilePath
    )
    {
        using var report = new LocalReport();

        // Load the .rdlc file
        using (var fileStream = File.OpenRead(rdlcFilePath))
        {
            report.LoadReportDefinition(fileStream);
        }

        // Add DataSources
        if (reportParam.DataSources?.Count > 0)
        {
            foreach (var ds in reportParam.DataSources)
            {
                report.DataSources.Add(new ReportDataSource(ds.Key, ds.Value));
            }
        }

        // Add Parameters correctly
        var parameters = new List<ReportParameter>();
        foreach (var p in reportParam.ReportParameters ?? [])
        {
            parameters.Add(new ReportParameter(p.Key, p.Value ?? string.Empty));
        }

        if (parameters.Count > 0)
        {
            report.SetParameters(parameters);
        }

        // Render
        string mimeType = string.Empty;
        string encoding = string.Empty;
        string fileNameExtension = string.Empty;
        Warning[] warnings = Array.Empty<Warning>();
        string[] streamIds = Array.Empty<string>();

        byte[] renderedBytes = report.Render(
            format: GetRenderFormat(reportParam.ReportType),
            deviceInfo: null,
            out mimeType,
            out encoding,
            out fileNameExtension,
            out streamIds,
            out warnings
        );

        return renderedBytes;
    }
    public byte[] GenerateSupplierWiseAvailableStockReport(
        ReportDataParam reportParam,
        string rdlcFilePath
    )
    {
        using var report = new LocalReport();

        // Load the .rdlc file
        using (var fileStream = File.OpenRead(rdlcFilePath))
        {
            report.LoadReportDefinition(fileStream);
        }

        // Add DataSources
        if (reportParam.DataSources?.Count > 0)
        {
            foreach (var ds in reportParam.DataSources)
            {
                report.DataSources.Add(new ReportDataSource(ds.Key, ds.Value));
            }
        }

        // Add Parameters correctly
        var parameters = new List<ReportParameter>();
        foreach (var p in reportParam.ReportParameters ?? [])
        {
            parameters.Add(new ReportParameter(p.Key, p.Value ?? string.Empty));
        }

        if (parameters.Count > 0)
        {
            report.SetParameters(parameters);
        }

        // Render
        string mimeType = string.Empty;
        string encoding = string.Empty;
        string fileNameExtension = string.Empty;
        Warning[] warnings = Array.Empty<Warning>();
        string[] streamIds = Array.Empty<string>();

        byte[] renderedBytes = report.Render(
            format: GetRenderFormat(reportParam.ReportType),
            deviceInfo: null,
            out mimeType,
            out encoding,
            out fileNameExtension,
            out streamIds,
            out warnings
        );

        return renderedBytes;
    }
    public byte[] GenerateTopSellingProductsReport(
        ReportDataParam reportParam,
        string rdlcFilePath
    )
    {
        using var report = new LocalReport();

        // Load the .rdlc file
        using (var fileStream = File.OpenRead(rdlcFilePath))
        {
            report.LoadReportDefinition(fileStream);
        }

        // Add DataSources
        if (reportParam.DataSources?.Count > 0)
        {
            foreach (var ds in reportParam.DataSources)
            {
                report.DataSources.Add(new ReportDataSource(ds.Key, ds.Value));
            }
        }

        // Add Parameters correctly
        var parameters = new List<ReportParameter>();
        foreach (var p in reportParam.ReportParameters ?? [])
        {
            parameters.Add(new ReportParameter(p.Key, p.Value ?? string.Empty));
        }

        if (parameters.Count > 0)
        {
            report.SetParameters(parameters);
        }

        // Render
        string mimeType = string.Empty;
        string encoding = string.Empty;
        string fileNameExtension = string.Empty;
        Warning[] warnings = Array.Empty<Warning>();
        string[] streamIds = Array.Empty<string>();

        byte[] renderedBytes = report.Render(
            format: GetRenderFormat(reportParam.ReportType),
            deviceInfo: null,
            out mimeType,
            out encoding,
            out fileNameExtension,
            out streamIds,
            out warnings
        );

        return renderedBytes;
    }
    public byte[] GenerateWarehouseWiseAvailableReport(
        ReportDataParam reportParam,
        string rdlcFilePath
    )
    {
        using var report = new LocalReport();

        // Load the .rdlc file
        using (var fileStream = File.OpenRead(rdlcFilePath))
        {
            report.LoadReportDefinition(fileStream);
        }

        // Add DataSources
        if (reportParam.DataSources?.Count > 0)
        {
            foreach (var ds in reportParam.DataSources)
            {
                report.DataSources.Add(new ReportDataSource(ds.Key, ds.Value));
            }
        }

        // Add Parameters correctly
        var parameters = new List<ReportParameter>();
        foreach (var p in reportParam.ReportParameters ?? [])
        {
            parameters.Add(new ReportParameter(p.Key, p.Value ?? string.Empty));
        }

        if (parameters.Count > 0)
        {
            report.SetParameters(parameters);
        }

        // Render
        string mimeType = string.Empty;
        string encoding = string.Empty;
        string fileNameExtension = string.Empty;
        Warning[] warnings = Array.Empty<Warning>();
        string[] streamIds = Array.Empty<string>();

        byte[] renderedBytes = report.Render(
            format: GetRenderFormat(reportParam.ReportType),
            deviceInfo: null,
            out mimeType,
            out encoding,
            out fileNameExtension,
            out streamIds,
            out warnings
        );

        return renderedBytes;
    }

    public byte[] GeneratePurchaseSalesComparisonReport(
        ReportDataParam reportParam,
        string rdlcFilePath
    )
    {
        using var report = new LocalReport();

        // Load the .rdlc file
        using (var fileStream = File.OpenRead(rdlcFilePath))
        {
            report.LoadReportDefinition(fileStream);
        }

        // Add DataSources
        if (reportParam.DataSources?.Count > 0)
        {
            foreach (var ds in reportParam.DataSources)
            {
                report.DataSources.Add(new ReportDataSource(ds.Key, ds.Value));
            }
        }

        // Add Parameters correctly
        var parameters = new List<ReportParameter>();
        foreach (var p in reportParam.ReportParameters ?? [])
        {
            parameters.Add(new ReportParameter(p.Key, p.Value ?? string.Empty));
        }

        if (parameters.Count > 0)
        {
            report.SetParameters(parameters);
        }

        // Render
        string mimeType = string.Empty;
        string encoding = string.Empty;
        string fileNameExtension = string.Empty;
        Warning[] warnings = Array.Empty<Warning>();
        string[] streamIds = Array.Empty<string>();

        byte[] renderedBytes = report.Render(
            format: GetRenderFormat(reportParam.ReportType),
            deviceInfo: null,
            out mimeType,
            out encoding,
            out fileNameExtension,
            out streamIds,
            out warnings
        );

        return renderedBytes;
    }

    public byte[] GenerateSalesOrderReport(
        ReportDataParam reportParam,
        string rdlcFilePath
    )
    {
        using var report = new LocalReport();

        // Load the .rdlc file
        using (var fileStream = File.OpenRead(rdlcFilePath))
        {
            report.LoadReportDefinition(fileStream);
        }

        // Add DataSources
        if (reportParam.DataSources?.Count > 0)
        {
            foreach (var ds in reportParam.DataSources)
            {
                report.DataSources.Add(new ReportDataSource(ds.Key, ds.Value));
            }
        }

        // Add Parameters correctly
        var parameters = new List<ReportParameter>();
        foreach (var p in reportParam.ReportParameters ?? [])
        {
            parameters.Add(new ReportParameter(p.Key, p.Value ?? string.Empty));
        }

        if (parameters.Count > 0)
        {
            report.SetParameters(parameters);
        }

        // Render
        string mimeType = string.Empty;
        string encoding = string.Empty;
        string fileNameExtension = string.Empty;
        Warning[] warnings = Array.Empty<Warning>();
        string[] streamIds = Array.Empty<string>();

        byte[] renderedBytes = report.Render(
            format: GetRenderFormat(reportParam.ReportType),
            deviceInfo: null,
            out mimeType,
            out encoding,
            out fileNameExtension,
            out streamIds,
            out warnings
        );

        return renderedBytes;
    }

    #endregion

    private byte[] GenerateUserDetailReportAsync(ReportDataParam reportParam, string rdlcFilePath)
    {
        using var report = new LocalReport();

        using (var fs = File.OpenRead(rdlcFilePath))
        {
            report.LoadReportDefinition(fs);
        }

        // Add your data source logic here (example)
        // report.DataSources.Add(new ReportDataSource("dsUsers", yourDataList));

        var parameters = new List<ReportParameter>();
        foreach (var p in reportParam.ReportParameters ?? new())
        {
            parameters.Add(new ReportParameter(p.Key, p.Value ?? string.Empty));
        }

        if (parameters.Count > 0)
            report.SetParameters(parameters);

        string mimeType,
            encoding,
            fileNameExtension;
        Warning[] warnings;
        string[] streamIds;

        return report.Render(
            GetRenderFormat(reportParam.ReportType),
            null,
            out mimeType,
            out encoding,
            out fileNameExtension,
            out streamIds,
            out warnings
        );
    }

    private static string GetRenderFormat(ReportType reportType)
    {
        return reportType switch
        {
            ReportType.PDF => "PDF",
            ReportType.XLS => "EXCEL",
            ReportType.WORD => "WORDOPENXML",
            _ => "PDF",
        };
    }
}
