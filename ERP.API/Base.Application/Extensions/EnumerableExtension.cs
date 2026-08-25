namespace Base.Application.Extensions;

public static class EnumerableExtension
{
    public static TEntity? Find<TEntity>(this ICollection<TEntity> entityList, Predicate<TEntity> match)
    {
        return entityList.FirstOrDefault(x => match(x));
    }

    public static List<TEntity> FindAll<TEntity>(this ICollection<TEntity> entityList, Predicate<TEntity> match)
    {
        return entityList.Where(x => match(x)).ToList();
    }
}
