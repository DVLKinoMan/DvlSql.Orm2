namespace DvlSql.Orm;

public abstract class DvlCommandDtoBaseIncludable<T>
    : DvlCommandDtoBase<T>, ICommandIncludable<T>, IQueryIncludable<T>
    where T : DvlSqlEntityBase
{
    public static Func<IIncludeExecutable<T>, IIncludeExecutable<T>>? CommandIncludesFunc { get; }
    public static Func<IUpdateIncludeExecutable<T>, IUpdateIncludeExecutable<T>>? UpdateIncludesFunc { get; }
    public static Func<IIncludable<T>, IIncludable<T>>? QueryIncludesFunc { get; }
    public static Func<IIncludeGrouping<T>, IIncludeGrouping<T>>? QueryGroupedIncludesFunc { get; }
}