using DvlSql.Expressions;

namespace DvlSql.Orm;

public interface IOrmFilterVisitor<TEntity> : IOrmFilterVisitor
    where TEntity : DvlSqlEntityBase
{
    IEntitySkipTakable<TEntity> GetExecutable(DvlSqlBinaryExpression binaryExp);
    IEntitySkipTakable<TEntity> GetExecutable(DvlSqlBinaryExpression binaryExp, List<string> includes);
    IEntitySkipTakable<TEntity> GetExecutable(DvlSqlBinaryExpression binaryExp, Func<IIncludeGrouping<TEntity>, IIncludeGrouping<TEntity>> includes);
}