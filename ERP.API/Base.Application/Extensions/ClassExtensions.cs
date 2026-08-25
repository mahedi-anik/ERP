using System.Collections;
using System.Reflection;

namespace Base.Application.Extensions;

public static class ClassExtensions
{
    public static List<FieldInfo> GetConstants(Type type)
    {
        FieldInfo[] fieldInfos = type.GetFields(BindingFlags.Public |
             BindingFlags.Static | BindingFlags.FlattenHierarchy);

        var fields = fieldInfos.Where(fi => fi.IsLiteral && !fi.IsInitOnly).ToList();

        return fields;
    }

    /// <summary>
    /// Maps properties from the source object to the destination object.
    /// </summary>
    public static TDestination Map<TDestination>(
        object source,
        Dictionary<string, string>? propertyMappings = null,
        string[]? excludedProperties = null)
        where TDestination : class, new()
    {
        ArgumentNullException.ThrowIfNull(source);

        var destination = new TDestination();
        MapProperties(
            source: source,
            destination: destination,
            propertyMappings: propertyMappings,
            excludedProperties: excludedProperties);
        return destination;
    }

    /// <summary>
    /// Maps a list of source objects to a list of destination objects.
    /// </summary>
    public static List<TDestination> MapList<TDestination>(IEnumerable<object> sourceList, string[]? excludedProperties = null)
        where TDestination : class, new()
    {
        if (sourceList == null)
        {
            return [];
        }

        var destinationList = new List<TDestination>();
        foreach (var source in sourceList)
        {
            var destination = Map<TDestination>(
                source: source,
                excludedProperties: excludedProperties);
            destinationList.Add(destination);
        }
        return destinationList;
    }

    /// <summary>
    /// Maps properties between two objects.
    /// </summary>
    public static void MapProperties(
        object source,
        object destination,
        Dictionary<string, string>? propertyMappings = null,
        string[]? excludedProperties = null)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(destination);

        var sourceProperties = source.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
        var destinationProperties = destination.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance)
                        .Where(p => excludedProperties == null || !excludedProperties.Contains(p.Name, StringComparer.OrdinalIgnoreCase));

        foreach (var sourceProperty in sourceProperties)
        {
            if (excludedProperties != null && excludedProperties.Contains(sourceProperty.Name, StringComparer.OrdinalIgnoreCase))
                continue;

            // Determine the destination property name
            var destinationPropertyName = propertyMappings != null && propertyMappings.ContainsKey(sourceProperty.Name)
                ? propertyMappings[sourceProperty.Name] // Use the mapped destination property name
                : sourceProperty.Name; // Default to the same name if no mapping is provided

            //var destinationProperty = destinationProperties.FirstOrDefault(p => p.Name == sourceProperty.Name &&
            //                                                                     p.PropertyType == sourceProperty.PropertyType);
            // Find the corresponding destination property
            var destinationProperty = destinationProperties.FirstOrDefault(p =>
                p.Name.Equals(destinationPropertyName, StringComparison.OrdinalIgnoreCase) &&
                p.PropertyType == sourceProperty.PropertyType &&
                p.CanWrite);

            if (destinationProperty != null)
            {
                var value = sourceProperty.GetValue(source);

                if (value != null)
                {
                    // Handle nested classes
                    if (IsComplexType(sourceProperty.PropertyType))
                    {
                        var nestedSource = value;
                        var nestedDestination = Activator.CreateInstance(destinationProperty.PropertyType);
                        MapProperties(nestedSource, nestedDestination);
                        destinationProperty.SetValue(destination, nestedDestination);
                    }
                    // Handle lists of classes
                    else if (typeof(IEnumerable).IsAssignableFrom(sourceProperty.PropertyType) &&
                             sourceProperty.PropertyType.IsGenericType &&
                             IsComplexType(sourceProperty.PropertyType.GetGenericArguments()[0]))
                    {
                        var sourceList = (IEnumerable)value;
                        var destinationListType = destinationProperty.PropertyType.GetGenericArguments()[0];
                        var destinationList = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(destinationListType));

                        foreach (var item in sourceList)
                        {
                            var nestedDestination = Activator.CreateInstance(destinationListType);
                            MapProperties(item, nestedDestination);
                            destinationList.Add(nestedDestination);
                        }

                        destinationProperty.SetValue(destination, destinationList);
                    }
                    else
                    {
                        destinationProperty.SetValue(destination, value);
                    }
                }
            }
        }
    }

    private static bool IsComplexType(Type type)
    {
        return type.IsClass && type != typeof(string);
    }
}
