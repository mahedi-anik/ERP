namespace Reporting.Application.DTOs.Responses
{
    public class FileResponse
    {
        public string ReportName { get; set; } = string.Empty;

        public string ReportType { get; set; } = string.Empty;

        public byte[] Bytes { get; set; } = new byte[] { };
    }
}
