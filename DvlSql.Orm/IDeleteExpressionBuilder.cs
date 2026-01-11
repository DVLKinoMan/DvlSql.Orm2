using System.Reflection;
using DvlSql.Expressions;
using DvlSql.Orm.Implementation;

namespace DvlSql.Orm;

public interface IDeleteExpressionBuilder<T> : IDisposable
    where T : DvlSqlEntityBase
{
    List<T> Values { get; }
    public List<object> DtoValues { get; }
    DvlSqlBinaryExpression WhereExpression { get; }

    static IDeleteExpressionBuilder<T> CreateDefault(IDvlSql dvlSql, IDvlSqlCache dvlSqlCache,
        INameProvider nameProvider, IDtoMapper dtoMapper,
        DvlSqlDbContextOptions dbContextOptions, DvlEntityWrapper<T>? entityWrapper = null) =>
        new DeleteExpressionBuilder<T>(dvlSql, dvlSqlCache, nameProvider, dtoMapper, dbContextOptions, entityWrapper);

    void VisitWhere(DvlSqlBinaryExpression binaryExpression);
    void VisitDelete(T value);
    void VisitDeleteRange(IEnumerable<T> values);
    void VisitDelete<TDto>(TDto value) where TDto : DvlCommandDtoBase<T>;
    void VisitDeleteRange<TDto>(IEnumerable<TDto> values) where TDto : DvlCommandDtoBase<T>;
    void VisitWhere(IEnumerable<object> keys);
    void VisitWhere(PropertyInfo prop, IEnumerable<object> keys);
    void SetValues(List<T> values);
    void SetDtoValues(List<object> values);

    Task<List<object>> ExecuteAsync(IDvlSqlConnection connection,
        int? timeout = default,
        CancellationToken cancellationToken = default);
}