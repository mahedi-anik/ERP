using System.Data;
using System.Globalization;
using System.Text;
using Newtonsoft.Json;

namespace Base.Application.Extensions;

public static class TypeConversionUtility
{
    public static int ConvertToInt(this string? value, int defaultValue = 0)
    {
        if (
            value is not null
            && !string.IsNullOrEmpty(value: value)
            && int.TryParse(s: value, result: out var convertedValue)
        )
            return convertedValue;

        return defaultValue;
    }

    public static float ConvertToFloat(this string value, float defaultValue = 0)
    {
        if (float.TryParse(s: value, result: out var convertedValue))
            return convertedValue;

        return defaultValue;
    }

    public static double ConvertToDouble(this string value, double defaultValue = 0)
    {
        if (double.TryParse(s: value, result: out var convertedValue))
            return convertedValue;

        return defaultValue;
    }

    public static DateTime ConvertToUtcDate(this string dateString)
    {
        // Parse the date string using the specified format
        var date = DateTime.ParseExact(
            s: dateString,
            format: "yyyy-MM-dd",
            provider: CultureInfo.InvariantCulture
        );

        // Convert the parsed date to UTC
        var utcDate = DateTime.SpecifyKind(value: date, kind: DateTimeKind.Utc);

        return utcDate;
    }

    public static bool TryConvertToUtcDateTime(this string? dateString, out DateTime date)
    {
        var convertedDateTime = dateString.ConvertToUtcDateTime();

        if (convertedDateTime is null)
        {
            date = DateTime.MinValue;
            return false;
        }

        date = convertedDateTime.Value;

        return true;
    }

    public static DateTime? ConvertToUtcDateTime(this string? value)
    {
        var datetimeFormats = new[]
        {
            "yyyy-MM-dd",
            "yyyy-MM-dd HH:mm:ss",
            "yyyy-MM-ddTHH:mm:ss",
            "yyyy-MM-dd HH:mm:ss zzz",
        };

        //If no time zone is specifies.
        if (
            DateTime.TryParseExact(
                s: value,
                formats: datetimeFormats,
                provider: CultureInfo.InvariantCulture,
                style: DateTimeStyles.None,
                result: out var output
            )
        )
        {
            var utcDate = DateTime.SpecifyKind(value: output, kind: DateTimeKind.Utc);
            return utcDate;
        }

        //If time zone is specified in date string.
        datetimeFormats = ["yyyy-MM-ddTHH:mm:ssZ", "yyyy-MM-ddTHH:mm:ss.fffZ"];
        if (
            DateTime.TryParseExact(
                s: value,
                formats: datetimeFormats,
                provider: CultureInfo.InvariantCulture,
                style: DateTimeStyles.AdjustToUniversal,
                result: out output
            )
        )
        {
            return output;
        }

        return null;
    }

    public static dynamic? ConvertToTypeValue(
        string propertyName,
        Type? type,
        object value,
        bool serialize,
        GeoCoordinateOrder? geoCoordinateOrder = null
    )
    {
        try
        {
            // Check if the type is null.
            ArgumentNullException.ThrowIfNull(argument: type);

            // For nullable types, get the underlying type and use that type in the switch statement.
            if (Nullable.GetUnderlyingType(nullableType: type) != null)
            {
                type = Nullable.GetUnderlyingType(nullableType: type);
            }

            return HandleTypeConversion(
                type: type,
                value: value,
                serialize: serialize,
                geoCoordinateOrder: geoCoordinateOrder
            );
        }
        catch (Exception ex)
        {
            throw new DataException(
                s: $"Can not convert Property Name: {propertyName}, Type:{type?.FullName}, Value: {value}",
                innerException: ex
            );
        }
    }

    private static dynamic? HandleTypeConversion(
        Type? type,
        object value,
        bool serialize,
        GeoCoordinateOrder? geoCoordinateOrder = null
    )
    {
        ArgumentNullException.ThrowIfNull(argument: type);

        if (type.IsEnum)
        {
            return HandleEnumConversion(type: type, value: value, serialize: serialize);
        }
        else if (type.IsPrimitiveType())
        {
            return HandlePrimitiveTypeConversion(type: type, value: value);
        }
        else if (type == typeof(string))
        {
            return HandleStringConversion(value: value);
        }
        else if (type == typeof(DateTime) || type == typeof(DateTime?))
        {
            return HandleDateTimeConversion(value: value, serialize: serialize);
        }
        else if (
            type == typeof(GeoCoordinatePoint)
            || type == typeof(GeoCoordinatePolygon)
            || type == typeof(GeoCoordinateMultiPolygon)
            || type == typeof(GeoCoordinateLineString)
        )
        {
            return HandleGeoCoordinateConversion(
                type: type,
                value: value,
                serialize: serialize,
                geoCoordinateOrder: geoCoordinateOrder
            );
        }
        else if (type == typeof(Country))
        {
            return HandleCountryConversion(value: value, serialize: serialize);
        }
        else if (type.IsClass || type.IsArray)
        {
            return HandleClassOrArrayConversion(type: type, value: value, serialize: serialize);
        }
        else
        {
            throw new NotImplementedException(message: $"{type.FullName} cannot be converted.");
        }
    }

    private static dynamic? HandleEnumConversion(Type type, object value, bool serialize)
    {
        var enumValue = ((IConvertible)value).ToString(provider: null);
        return serialize
            ? Enum.Parse(enumType: type, value: enumValue, ignoreCase: true).ToString()
            : Enum.Parse(enumType: type, value: enumValue, ignoreCase: true);
    }

    private static dynamic? HandleClassOrArrayConversion(Type type, object value, bool serialize)
    {
        return serialize
            ? JsonConvert.SerializeObject(value: value)
            : JsonConvert.DeserializeObject(value: value.ToString() ?? string.Empty, type: type);
    }

    private static dynamic? HandlePrimitiveTypeConversion(Type type, object value)
    {
        return Convert.ChangeType(value: value, conversionType: type);
    }

    private static dynamic? HandleStringConversion(object value)
    {
        return ((IConvertible)value).ToString(provider: null);
    }

    private static dynamic? HandleDateTimeConversion(object value, bool serialize)
    {
        var dateTime = ((IConvertible)value).ToDateTime(provider: null);
        dateTime = DateTime.SpecifyKind(value: dateTime, kind: DateTimeKind.Utc);

        return serialize
            ? dateTime.ToString(
                format: "yyyy-MM-dd HH:mm:ss",
                provider: CultureInfo.InvariantCulture
            )
            : dateTime;
    }

    private static dynamic? HandleGeoCoordinateConversion(
        Type type,
        object value,
        bool serialize,
        GeoCoordinateOrder? geoCoordinateOrder = null
    )
    {
        var stringValue = value?.ToString() ?? string.Empty;

        if (type == typeof(GeoCoordinatePoint))
        {
            return serialize
                ? ConvertGeoCoordinatePointToString(
                    value: (GeoCoordinatePoint?)value,
                    geoCoordinateOrder: geoCoordinateOrder
                )
                : ConvertStringToGeoCoordinatePoint(
                    value: stringValue,
                    geoCoordinateOrder: geoCoordinateOrder
                );
        }
        else if (type == typeof(GeoCoordinatePolygon))
        {
            return serialize
                ? ConvertGeoCoordinatePolygonToString(
                    value: (GeoCoordinatePolygon?)value,
                    geoCoordinateOrder: geoCoordinateOrder
                )
                : ConvertStringToGeoCoordinatePolygon(
                    value: stringValue,
                    geoCoordinateOrder: geoCoordinateOrder
                );
        }
        else if (type == typeof(GeoCoordinateMultiPolygon))
        {
            return serialize
                ? ConvertGeoCoordinateMultiPolygonToString(
                    value: (GeoCoordinateMultiPolygon?)value,
                    geoCoordinateOrder: geoCoordinateOrder
                )
                : ConvertStringToGeoCoordinateMultiPolygon(
                    value: stringValue,
                    geoCoordinateOrder: geoCoordinateOrder
                );
        }
        else if (type == typeof(GeoCoordinateLineString))
        {
            return serialize
                ? ConvertGeoCoordinatePolylineToString(
                    value: (GeoCoordinateLineString?)value,
                    geoCoordinateOrder: geoCoordinateOrder
                )
                : ConvertStringToGeoCoordinatePolyline(
                    value: stringValue,
                    geoCoordinateOrder: geoCoordinateOrder
                );
        }
        else
        {
            throw new NotImplementedException(message: $"{type.FullName} cannot be converted.");
        }
    }

    private static dynamic? HandleCountryConversion(object value, bool serialize)
    {
        if (serialize)
        {
            return value as Country is Country country ? country.Name : string.Empty;
        }
        else
        {
            var stringValue = value?.ToString() ?? string.Empty;
            return stringValue is not null && !string.IsNullOrEmpty(value: stringValue)
                ? new Country(name: stringValue)
                : null;
        }
    }

    private static bool IsPrimitiveType(this Type type)
    {
        return type == typeof(short)
            || type == typeof(short?)
            || type == typeof(ushort)
            || type == typeof(ushort?)
            || type == typeof(int)
            || type == typeof(int?)
            || type == typeof(uint)
            || type == typeof(uint?)
            || type == typeof(long)
            || type == typeof(long?)
            || type == typeof(ulong)
            || type == typeof(ulong?)
            || type == typeof(decimal)
            || type == typeof(decimal?)
            || type == typeof(double)
            || type == typeof(double?)
            || type == typeof(float)
            || type == typeof(float?)
            || type == typeof(bool)
            || type == typeof(bool?)
            || type == typeof(byte)
            || type == typeof(byte?)
            || type == typeof(sbyte)
            || type == typeof(sbyte?)
            || type == typeof(char)
            || type == typeof(char?);
    }

    public static string ConvertGeoCoordinatePointToString(
        GeoCoordinatePoint? value,
        GeoCoordinateOrder? geoCoordinateOrder = GeoCoordinateOrder.LONG_LAT
    )
    {
        if (value is null)
            return string.Empty;

        return value.coordinates.ToPointToString(geoCoordinateOrder: geoCoordinateOrder);
    }

    public static string ConvertGeoCoordinatePolylineToString(
        GeoCoordinateLineString? value,
        GeoCoordinateOrder? geoCoordinateOrder = GeoCoordinateOrder.LONG_LAT
    )
    {
        if (value is null)
            return string.Empty;

        StringBuilder csvPoly = new();
        csvPoly.Append(value: '[');
        csvPoly.AppendJoin(
            separator: ",",
            values: value.coordinates.Select(selector: point =>
                point.ToPointToString(geoCoordinateOrder: geoCoordinateOrder)
            )
        );
        csvPoly.Append(value: ']');
        var res = csvPoly.ToString();
        return res;
    }

    private static string ConvertGeoCoordinatePolygonToString(
        GeoCoordinatePolygon? value,
        GeoCoordinateOrder? geoCoordinateOrder = GeoCoordinateOrder.LONG_LAT
    )
    {
        if (value is not null)
        {
            StringBuilder csvPoly = new();
            List<string> points;

            csvPoly.Append(value: '[');
            foreach (var ring in value.coordinates)
            {
                csvPoly.Append(value: '[');
                points = [];
                foreach (var point in ring)
                {
                    points.Add(point.ToPointToString(geoCoordinateOrder: geoCoordinateOrder));
                }
                csvPoly.AppendJoin(separator: ",", values: points);
                csvPoly.Append(value: ']');
            }
            csvPoly.Append(value: ']');
            var res = csvPoly.ToString();
            return res;
        }
        else
        {
            return string.Empty;
        }
    }

    public static string ConvertGeoCoordinateMultiPolygonToString(
        GeoCoordinateMultiPolygon? value,
        GeoCoordinateOrder? geoCoordinateOrder = null
    )
    {
        if (value is not null)
        {
            StringBuilder csvMultiPoly = new();
            StringBuilder csvPoly;
            List<string> polyList = [];
            List<string> points;
            csvMultiPoly.Append(value: '[');
            foreach (var polygon in value.coordinates)
            {
                csvPoly = new StringBuilder(value: "[");
                foreach (var ring in polygon)
                {
                    csvPoly.Append(value: '[');
                    points = [];
                    foreach (var point in ring)
                    {
                        points.Add(point.ToPointToString(geoCoordinateOrder: geoCoordinateOrder));
                    }
                    csvPoly.AppendJoin(separator: ",", values: points);
                }
                csvPoly.Append(value: ']');
                csvPoly.Append(value: ']');
                polyList.Add(csvPoly.ToString());
            }
            csvMultiPoly.AppendJoin(separator: ",", values: polyList);
            csvMultiPoly.Append(value: ']');
            var res = csvMultiPoly.ToString();
            return res;
        }
        else
        {
            return string.Empty;
        }
    }

    private static GeoCoordinatePoint? ConvertStringToGeoCoordinatePoint(
        string value,
        GeoCoordinateOrder? geoCoordinateOrder = null
    )
    {
        var coordinates = JsonConvert.DeserializeObject<double[]>(value: value);

        if (coordinates is not null)
            AdjustCoordinateOrderForPoint(point: coordinates, coordinateOrder: geoCoordinateOrder);

        GeoCoordinatePoint geoCoordinatePoint = new() { coordinates = coordinates ?? [] };
        return geoCoordinatePoint;
    }

    private static GeoCoordinateLineString? ConvertStringToGeoCoordinatePolyline(
        string value,
        GeoCoordinateOrder? geoCoordinateOrder = null
    )
    {
        var coordinates = JsonConvert.DeserializeObject<double[][]>(value: value);

        if (coordinates is not null)
        {
            foreach (var coordinate in coordinates)
            {
                AdjustCoordinateOrderForPoint(
                    point: coordinate,
                    coordinateOrder: geoCoordinateOrder
                );
            }
        }

        GeoCoordinateLineString geoCoordinatePolyline = new() { coordinates = coordinates ?? [] };
        return geoCoordinatePolyline;
    }

    private static GeoCoordinatePolygon? ConvertStringToGeoCoordinatePolygon(
        string value,
        GeoCoordinateOrder? geoCoordinateOrder = null
    )
    {
        var coordinates = JsonConvert.DeserializeObject<double[][][]>(value: value);

        if (coordinates is not null)
            AdjustCoordinateOrderForPolygon(
                coordinates: coordinates,
                coordinateOrder: geoCoordinateOrder
            );

        GeoCoordinatePolygon geoCoordinatePolygon = new() { coordinates = coordinates ?? [] };
        return geoCoordinatePolygon;
    }

    private static GeoCoordinateMultiPolygon? ConvertStringToGeoCoordinateMultiPolygon(
        string value,
        GeoCoordinateOrder? geoCoordinateOrder = null
    )
    {
        var coordinates = JsonConvert.DeserializeObject<double[][][][]>(value: value);

        if (coordinates is not null)
            AdjustCoordinateOrderForMultipolygon(
                coordinates: coordinates,
                coordinateOrder: geoCoordinateOrder
            );

        GeoCoordinateMultiPolygon geoCoordinateMultiPolygon = new()
        {
            coordinates = coordinates ?? [],
        };
        return geoCoordinateMultiPolygon;
    }

    private static void AdjustCoordinateOrderForPoint(
        double[] point,
        GeoCoordinateOrder? coordinateOrder
    )
    {
        if (coordinateOrder == GeoCoordinateOrder.LAT_LONG)
        {
            // Swap the order if it's "LatitudeLongitude"
            var temp = point[0];
            point[0] = point[1];
            point[1] = temp;
        }
    }

    private static void AdjustCoordinateOrderForPolygon(
        double[][][] coordinates,
        GeoCoordinateOrder? coordinateOrder
    )
    {
        if (coordinateOrder == GeoCoordinateOrder.LAT_LONG)
        {
            // Swap the order if it's "LatitudeLongitude"
            foreach (var ring in coordinates)
            {
                foreach (var ppoint in ring)
                {
                    var temp = ppoint[0];
                    ppoint[0] = ppoint[1];
                    ppoint[1] = temp;
                }
            }
        }
    }

    private static void AdjustCoordinateOrderForMultipolygon(
        double[][][][] coordinates,
        GeoCoordinateOrder? coordinateOrder
    )
    {
        if (coordinateOrder == GeoCoordinateOrder.LAT_LONG)
        {
            // Swap the order if it's "LatitudeLongitude"
            foreach (var polygon in coordinates)
            {
                foreach (var ring in polygon)
                {
                    foreach (var mpoint in ring)
                    {
                        var temp = mpoint[0];
                        mpoint[0] = mpoint[1];
                        mpoint[1] = temp;
                    }
                }
            }
        }
    }
}
