using DvlSql.Orm.Implementation;

namespace DvlSql.Orm;

public interface IInsertExpressionBuilder<T> where T : DvlSqlEntityBase
{
    List<T> Values { get; }

    static IInsertExpressionBuilder<T> CreateDefault(IDvlSql dvlSql, INameProvider nameProvider,
        IDtoMapper dtoMapper,
        DvlSqlDbContextOptions dbContextOptions) =>
        new InsertExpressionBuilder<T>(dvlSql, nameProvider, dtoMapper, dbContextOptions);

    void VisitAdd(T value);
    void VisitAddRange(IEnumerable<T> values);
    void VisitAdd<TDto>(TDto value) where TDto : DvlDtoBase<T>;
    void VisitAddRange<TDto>(IEnumerable<TDto> values) where TDto : DvlDtoBase<T>;
    void VisitIncludeMap(Include include);

    Task<List<object>> ExecuteAsync(IDvlSqlConnection connection,
        int? timeout = default,
        CancellationToken cancellationToken = default);
}