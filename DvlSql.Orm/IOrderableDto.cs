using DvlSql.Expressions;

namespace DvlSql.Orm;

public interface IOrderableDto<T> where T : DvlSqlEntityBase
{
    
    ISkipTakableDto<T> OrderBy<TKey>(DvlSqlMemberExpression<TKey> memberExpression, bool nullValuesFirst = false);

    ISkipTakableDto<T> OrderByDescending<TKey>(DvlSqlMemberExpression<TKey> memberExpression, bool nullValuesLast = true);
    
    ISkipTakableDto<T> OrderBy<TKey>(DvlSqlGroupBySelectableExpression<TKey> memberExpression, bool nullValuesFirst = false);

    ISkipTakableDto<T> OrderByDescending<TKey>(DvlSqlGroupBySelectableExpression<TKey> memberExpression, bool nullValuesLast = true);
}