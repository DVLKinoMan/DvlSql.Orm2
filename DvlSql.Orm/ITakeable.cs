namespace DvlSql.Orm;

public interface ITakeable<T> : IExecutable<T>
{
    IExecutable<T> Take(int count);

    IExecutable<T> Take(Range range);
}

public interface IEntityTakeable<T> : IEntityExecutable<T>
    where T : DvlSqlEntityBase
{
    IEntityExecutable<T> Take(int count);

    IEntityExecutable<T> Take(Range range);
}