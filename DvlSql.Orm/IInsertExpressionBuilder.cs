using DvlSql.Orm.Implementation;

namespace DvlSql.Orm;

public interface IInsertExpressionBuilder<T> where T : DvlSqlEntityBase
{
    List<T> Values { get; }
    List<object> DtoValues { get; }

    static IInsertExpressionBuilder<T> CreateDefault(IDvlSql dvlSql, IDvlSqlCache dvlSqlCache, INameProvider nameProvider,
        IDtoMapper dtoMapper,
        DvlSqlDbContextOptions dbContextOptions) =>
        new InsertExpressionBuilder<T>(dvlSql, dvlSqlCache, nameProvider, dtoMapper, dbContextOptions);

    void VisitAdd(T value);
    void VisitAddRange(IEnumerable<T> values);
    void VisitAdd<TDto>(TDto value) where TDto : DvlCommandDtoBase<T>;
    void VisitAddRange<TDto>(IEnumerable<TDto> values) where TDto : DvlCommandDtoBase<T>;
    void VisitIncludeMap(Include include);

    Task<List<object>> ExecuteAsync(IDvlSqlConnection connection,
        int? timeout = default,
        CancellationToken cancellationToken = default);
}