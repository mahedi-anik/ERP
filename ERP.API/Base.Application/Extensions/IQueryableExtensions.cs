using System.Linq.Expressions;

namespace Base.Application.Extensions;

public static class IQueryableExtensions
{
    public static IQueryable<T> OrderByDynamic<T>(
        this IQueryable<T> source,
        string sortField,
        bool descending = false
    )
    {
        var parameter = Expression.Parameter(typeof(T), "x");

        Expression propertyAccess = parameter;
        foreach (var member in sortField.Split('.'))
        {
            propertyAccess = Expression.PropertyOrField(propertyAccess, member);
        }

        var orderByExp = Expression.Lambda(propertyAccess, parameter);
        string methodName = descending ? "OrderByDescending" : "OrderBy";

        var resultExp = Expression.Call(
            typeof(Queryable),
            methodName,
            new Type[] { typeof(T), propertyAccess.Type },
            source.Expression,
            Expression.Quote(orderByExp)
        );

        return source.Provider.CreateQuery<T>(resultExp);
    }
}
