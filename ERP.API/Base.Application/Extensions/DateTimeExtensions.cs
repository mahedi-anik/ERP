using System.Globalization;

namespace Base.Application.Extensions;

public static class DateTimeExtensions
{
    public static DateTime ConvertToUTCDate(this DateTime dateValue)
    {
        return new DateTime(
            dateValue.Year,
            dateValue.Month,
            dateValue.Day,
            0,
            0,
            0,
            DateTimeKind.Utc
        );
    }

    public static int ConvertToUnixTimeStamp(this DateTime dateValue)
    {
        return (int)dateValue.Subtract(DateTime.UnixEpoch).TotalSeconds;
    }

    public static DateTime ConvertToDateTime(this int timeStamp)
    {
        var dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(timeStamp);
        return dateTimeOffset.DateTime;
    }

    public static string ToStandardDateTimeString(this DateTime dateValue)
    {
        return dateValue.ToString(
            format: "dd-MMM-yyyy, hh:mm:ss tt",
            provider: CultureInfo.InvariantCulture
        );
    }

    public static string ToStandardUTCDateTimeString(this DateTime dateValue)
    {
        return dateValue.ToString(
            format: "dd-MMM-yyyy, hh:mm tt 'UTC'",
            provider: CultureInfo.InvariantCulture
        );
    }

    public static string ToDateString_MMM_YYYY(this DateTime dateValue)
    {
        return dateValue.ToString(format: "MMM-yyyy", provider: CultureInfo.InvariantCulture);
    }

    public static string ToDateString_YYYY(this DateTime dateValue)
    {
        return dateValue.ToString(format: "yyyy", provider: CultureInfo.InvariantCulture);
    }

    public static string ToDateString_YYYY_MM_DD(this DateTime dateValue)
    {
        return dateValue.ToString(format: "yyyy-MM-dd", provider: CultureInfo.InvariantCulture);
    }

    public static string ToTimeString_HH_TT(this DateTime dateValue)
    {
        return dateValue.ToString(format: "HH tt", provider: CultureInfo.InvariantCulture);
    }

    public static string ToTimeString_HH_MM_TT(this DateTime dateValue)
    {
        return dateValue.ToString(format: "HH:mm tt", provider: CultureInfo.InvariantCulture);
    }

    public static string ToDateTimeString_YYYY_MM_DD__HH_MM_SS(this DateTime dateValue)
    {
        return dateValue.ToString(
            format: "yyyy-MM-dd HH:mm:ss",
            provider: CultureInfo.InvariantCulture
        );
    }

    public static string ToDateTimeString_YYYY_MM_DD__HH_MM_SS_Z(this DateTime dateValue)
    {
        return dateValue.ToString(
            format: "yyyy-MM-ddTHH:mm:ssZ",
            provider: CultureInfo.InvariantCulture
        );
    }

    public static bool IsEqualTo(this DateTime dateTime1, DateTime dateTime2)
    {
        return dateTime1.ToStandardDateTimeString().Equals(dateTime2.ToStandardDateTimeString());
    }

    public static int GetYearMonth(this DateTime date)
    {
        return date.Year * 100 + date.Month;
    }

    public static DateTime GetEndOfDay(this DateTime date)
    {
        return new DateTime(
            year: date.Year,
            month: date.Month,
            day: date.Day,
            hour: 23,
            minute: 59,
            second: 59,
            kind: DateTimeKind.Utc
        );
    }

    public static DateTime GetBeginningOfDay(this DateTime date)
    {
        return new DateTime(
            year: date.Year,
            month: date.Month,
            day: date.Day,
            hour: 0,
            minute: 0,
            second: 0,
            kind: DateTimeKind.Utc
        );
    }

    public static DateTime GetBeginningOfMonth(this DateTime date)
    {
        return new DateTime(
            year: date.Year,
            month: date.Month,
            day: 1,
            hour: 0,
            minute: 0,
            second: 0,
            kind: DateTimeKind.Utc
        );
    }

    public static string ConvertSecondsToTimeString(long totalSeconds)
    {
        // Calculate the time components
        long days = totalSeconds / (24 * 3600);
        totalSeconds %= 24 * 3600;

        long hours = totalSeconds / 3600;
        totalSeconds %= 3600;

        long minutes = totalSeconds / 60;
        long seconds = totalSeconds % 60;

        // Build the result string conditionally
        var result = new List<string>();

        if (days > 0)
            result.Add($"{days} days");

        if (hours > 0)
            result.Add($"{hours} hours");

        if (minutes > 0)
            result.Add($"{minutes} minutes");

        if (seconds > 0)
            result.Add($"{seconds} seconds");

        return string.Join(", ", result);
    }
}
