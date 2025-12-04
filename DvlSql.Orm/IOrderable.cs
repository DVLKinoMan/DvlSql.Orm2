using DvlSql.Expressions;

namespace DvlSql.Orm;

public interface IOrderable<T>
{
    ISkipTakable<T> OrderBy<TKey>(DvlSqlMemberExpression<TKey> memberExpression, bool nullValuesFirst = false);

    ISkipTakable<T> OrderByDescending<TKey>(DvlSqlMemberExpression<TKey> memberExpression, bool nullValuesLast = true);

    ISkipTakable<T> OrderBy<TKey>(DvlSqlGroupBySelectableExpression<TKey> memberExpression,
        bool nullValuesFirst = false);

    ISkipTakable<T> OrderByDescending<TKey>(DvlSqlGroupBySelectableExpression<TKey> memberExpression,
        bool nullValuesLast = true);
}

public interface IEntityOrderable<T>
    where T : DvlSqlEntityBase
{
    IEntitySkipTakable<T> OrderBy<TKey>(DvlSqlMemberExpression<TKey> memberExpression, bool nullValuesFirst = false);

    IEntitySkipTakable<T> OrderByDescending<TKey>(DvlSqlMemberExpression<TKey> memberExpression,
        bool nullValuesLast = true);

    IEntitySkipTakable<T> OrderBy<TKey>(DvlSqlGroupBySelectableExpression<TKey> memberExpression,
        bool nullValuesFirst = false);

    IEntitySkipTakable<T> OrderByDescending<TKey>(DvlSqlGroupBySelectableExpression<TKey> memberExpression,
        bool nullValuesLast = true);
}