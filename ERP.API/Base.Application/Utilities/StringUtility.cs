using Base.Application.Extensions;

namespace Base.Application.Utilities;

public static class StringUtility
{
    public static object GetValueOrDefault(this string? value)
    {
        return value is null || value.IsNullOrBlank() ? string.Empty : value;
    }
}
