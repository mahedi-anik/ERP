using Base.Application.Extensions;

namespace Base.Application.Utilities;

public static class DBUtility
{
    public static object GetDBNullOrValue(this string? value)
    {
        return value is null || value.IsNullOrBlank() ? DBNull.Value : value;
    }
}
