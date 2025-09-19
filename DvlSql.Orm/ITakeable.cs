namespace DvlSql.Orm;

public interface ITakeable<T> : IExecutable<T>
{
    IExecutable<T> Take(int count);
    
    IExecutable<T> Take(Range range);
}