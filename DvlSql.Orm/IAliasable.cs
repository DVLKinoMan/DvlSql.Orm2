namespace DvlSql.Orm;

public interface IAliasable<T>
    where T : DvlSqlEntityBase
{
    IAliasResult<T> As(out DvlEntityWrapper<T> entity);
}

public interface IAliasResult<T> : IJoinable<T>, ISelectable<T>, IIncludable<T>, IGroupable<T>, IRemovable<T>,
    IUpdateable<T>
    where T : DvlSqlEntityBase
{
    DvlEntityWrapper<T> GetCurrentEntityWrapper();
}