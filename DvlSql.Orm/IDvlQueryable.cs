namespace DvlSql.Orm;

public interface IDvlQueryable<T> : IAliasable<T>, IDvlQueryableWithoutAlias<T>, IAddable<T>, IRemovable<T>,
    IUpdateable<T>
    where T : DvlSqlEntityBase
{
}

public interface IDvlQueryableWithoutAlias<T> : IJoinable<T>, ISelectable<T>, IIncludable<T>, IGroupable<T>
    where T : DvlSqlEntityBase
{
}