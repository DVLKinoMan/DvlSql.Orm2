namespace DvlSql.Orm;

public abstract class DvlQueryDtoBaseIncludable<T> : DvlQueryDtoBase<T>, IQueryIncludable<T>
    where T : DvlSqlEntityBase
{
    public static Func<IIncludable<T>, IIncludable<T>>? QueryIncludesFunc { get; }
    public static Func<IIncludeGrouping<T>, IIncludeGrouping<T>>? QueryGroupedIncludesFunc { get; }
}