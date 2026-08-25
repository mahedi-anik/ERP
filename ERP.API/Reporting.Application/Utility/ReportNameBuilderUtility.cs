using static Reporting.Domain.Enums.Enums;

namespace Reporting.Application.Utility;

public static class ReportNameBuilderUtility
{
    public static string GetReportName(string reportName, ReportType reportType)
    {
        var outputFileName = "";

        switch (reportType)
        {
            case ReportType.XLS:
                outputFileName = reportName + ".xls";
                break;
            case ReportType.WORD:
                outputFileName = reportName + ".doc";
                break;
            default:
                outputFileName = reportName + ".pdf";
                break;
        }

        return outputFileName;
    }
}
