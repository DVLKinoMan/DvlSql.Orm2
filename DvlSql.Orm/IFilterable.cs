using DvlSql.Expressions;

namespace DvlSql.Orm;

public interface IFilterable<T>
    where T : DvlSqlEntityBase
{
    ISelectable<T> Where(DvlSqlBinaryExpression binaryExpression);
}