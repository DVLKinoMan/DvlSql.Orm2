using System.Linq.Expressions;
using System.Reflection;
using DvlSql.Expressions;
using DvlSql.Orm.Implementation;

namespace DvlSql.Orm;

public interface IDeleteExpressionBuilder<T> where T : DvlSqlEntityBase
{
    List<T> Values { get; }
    DvlSqlBinaryExpression WhereExpression { get; }

    static IDeleteExpressionBuilder<T> CreateDefault(IDvlSql dvlSql, IDvlSqlCache dvlSqlCache, INameProvider nameProvider,
        DvlSqlDbContextOptions dbContextOptions, DvlEntityWrapper<T>? entityWrapper = null) =>
        new DeleteExpressionBuilder<T>(dvlSql, dvlSqlCache, nameProvider, dbContextOptions, entityWrapper);

    void VisitWhere(DvlSqlBinaryExpression binaryExpression);
    void VisitDelete(T value);
    void VisitDeleteRange(IEnumerable<T> values);
    void VisitWhere(IEnumerable<object> keys);
    void VisitWhere(PropertyInfo prop, IEnumerable<object> keys);
    void SetValues(List<T> values);

    Task<List<object>> ExecuteAsync(IDvlSqlConnection connection,
        int? timeout = default,
        CancellationToken cancellationToken = default);
}