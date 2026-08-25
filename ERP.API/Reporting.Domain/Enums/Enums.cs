namespace Reporting.Domain.Enums
{
    public class Enums
    {
        public enum ReportType
        {
            PDF,
            XLS,
            WORD,
        }

        public enum ReportName
        {
            StudentDetailReport,
            StudentListReport,
            CourseDetailReport,
            CourseListReport,
        }
        public enum ComparisonPeriod
        {
            Daily = 1,
            Weekly = 2,
            Monthly = 3,
            Quarterly = 4,
            Yearly = 5
        }
    }
}
