namespace Base.Application.Extensions;

public static class ArrayExtensions
{
    /// <summary>
    /// Add new element at the end of the Array and Return new Array with new element.
    /// </summary>
    public static TEntity[] Push<TEntity>(this TEntity[] array, TEntity appendElement)
    {
        return array.PushRange(appendedList: [appendElement]);
    }

    /// <summary>
    /// Returns the first element that matches the conditions defined by the specified predicate.
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="array"></param>
    /// <param name="predicate"></param>
    /// <returns></returns>
    public static TEntity? Find<TEntity>(this TEntity[] array, Predicate<TEntity> predicate)
    {
        if (array is null || array.Length == 0)
        {
            return default;
        }

        return Array.Find(array: array, match: predicate);
    }

    /// <summary>
    /// Returns all elements that matches the conditions defined by the specified predicate.
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="array"></param>
    /// <param name="predicate"></param>
    /// <returns></returns>
    public static TEntity[] FindAll<TEntity>(this TEntity[] array, Predicate<TEntity> predicate)
    {
        if (array is null || array.Length == 0)
        {
            return [];
        }

        return Array.FindAll(array: array, match: predicate);
    }

    /// <summary>
    /// Returns True if all elements in the Array match the conditions defined by the specified predicate.
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="array"></param>
    /// <param name="predicate"></param>
    /// <returns></returns>
    public static bool TrueForAll<TEntity>(this TEntity[] array, Predicate<TEntity> predicate)
    {
        if (array is null || array.Length == 0)
        {
            return false;
        }

        return Array.TrueForAll(array: array, match: predicate);
    }

    /// <summary>
    /// Returns True if any element in the Array match the conditions defined by the specified predicate.
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="array"></param>
    /// <param name="predicate"></param>
    /// <returns></returns>
    public static bool Exists<TEntity>(this TEntity[] array, Predicate<TEntity> predicate)
    {
        if (array is null || array.Length == 0)
        {
            return false;
        }

        return Array.Exists(array: array, match: predicate);
    }

    /// <summary>
    /// Add new elements at the end of the Array and Return new Array with new elements.
    /// </summary>
    public static TEntity[] PushRange<TEntity>(
        this TEntity[] array,
        IEnumerable<TEntity> appendedList
    )
    {
        var originalValueList = new List<TEntity>();
        originalValueList.AddRange(collection: array);
        originalValueList.AddRange(collection: appendedList);
        return [.. originalValueList];
    }

    /// <summary>
    /// Removes the first occurrence of a specific object from the Array.
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="array"></param>
    /// <param name="element"></param>
    /// <returns></returns>
    public static TEntity[] Remove<TEntity>(this TEntity[] array, TEntity element)
    {
        var originalValueList = new List<TEntity>();
        originalValueList.AddRange(collection: array);
        originalValueList.Remove(element);
        return [.. originalValueList];
    }

    public static bool AreArraysEqual(string[] array1, string[] array2)
    {
        // Check if both arrays are not null
        if (array1 == null || array2 == null)
        {
            return false;
        }

        // Check if both arrays have the same length
        if (array1.Length != array2.Length)
        {
            return false;
        }

        // Sort both arrays and compare element-wise
        Array.Sort(array: array1);
        Array.Sort(array: array2);

        for (int i = 0; i < array1.Length; i++)
        {
            if (array1[i] != array2[i])
            {
                return false;
            }
        }

        return true;
    }
}
