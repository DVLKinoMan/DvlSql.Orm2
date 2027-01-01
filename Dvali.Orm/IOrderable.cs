using DvlSql.Expressions;

namespace Dvali.Orm;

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
    /// <summary>
    /// Removes the ordering added so far, including the one kept from a previous read on the same set.
    /// </summary>
    IEntitySkipTakable<T> ClearOrdering();

    IEntitySkipTakable<T> OrderBy<TKey>(DvlSqlMemberExpression<TKey> memberExpression, bool nullValuesFirst = false);

    IEntitySkipTakable<T> OrderByDescending<TKey>(DvlSqlMemberExpression<TKey> memberExpression,
        bool nullValuesLast = true);

    IEntitySkipTakable<T> OrderBy<TKey>(DvlSqlGroupBySelectableExpression<TKey> memberExpression,
        bool nullValuesFirst = false);

    IEntitySkipTakable<T> OrderByDescending<TKey>(DvlSqlGroupBySelectableExpression<TKey> memberExpression,
        bool nullValuesLast = true);
}