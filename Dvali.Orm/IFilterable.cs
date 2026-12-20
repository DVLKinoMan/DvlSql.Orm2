using DvlSql.Expressions;

namespace Dvali.Orm;

public interface IFilterable<T>
    where T : DvlSqlEntityBase
{
    ISelectable<T> Where(DvlSqlBinaryExpression binaryExpression);
}