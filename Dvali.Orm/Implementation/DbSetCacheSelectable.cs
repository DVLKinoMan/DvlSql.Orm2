using DvlSql.Expressions;
using Dvali.Orm.Extensions;

namespace Dvali.Orm.Implementation;

internal partial class DbSetCache<TEntity>
{
    public override IDvlQueryableWithoutAlias<TEntity> Where(DvlSqlBinaryExpression binaryExpression)
    {
        FullSelectExpressionBuilder.AddWhere(binaryExpression);
        return this;
    }

    private List<Include> AddSelectsWithIncludes<TResult>(DvlSqlMemberExpression<TResult> result,
        List<Include> includes)
    {
        FullSelectExpressionBuilder.AddSelect(result);

        var list = includes.GetEntityIncludes<TResult>().ToList();
        if (list.Count == 0)
            return [];

        FullSelectExpressionBuilder.AddSelect(list);
        return list;
    }

    public override ISkipTakable<TResult> Select<TResult>(DvlSqlMemberExpression<TResult> result)
    {
        var (includes, otherIncludes) = Includes.Values.PartitionByPredicate(v => v is { IsRoot: true, Depth: 0 });

        var resultIncludes = AddSelectsWithIncludes(result, includes).ToArray();
        var collectionIncludes = otherIncludes.Where(inc => inc is { IsRoot: true, Depth: > 0 }).ToArray();
        // .GetEntityIncludes<TResult>().ToArray();
        //todo maybe remove not needed joins

        return new DbSetCacheExecutable<TResult>(DvlSql, FullSelectExpressionBuilder, resultIncludes,
            collectionIncludes);
    }

    public override ISkipTakable<(TResult1, TResult2)> Select<TResult1, TResult2>(
        DvlSqlMemberExpression<TResult1> result1, DvlSqlMemberExpression<TResult2> result2)
    {
        var (includes, otherIncludes) = Includes.Values.PartitionByPredicate(v => v is { IsRoot: true, Depth: 0 });

        var resultIncludes = System.Exts.Extensions.Concat(AddSelectsWithIncludes(result1, includes),
            AddSelectsWithIncludes(result2, includes)).ToArray();
        var collectionIncludes = otherIncludes.Where(inc => inc is { IsRoot: true, Depth: > 0 })
            // .GetEntityIncludes(
            //         typeof(TResult1),
            //         typeof(TResult2))
            .ToArray();

        return new DbSetCacheExecutable<(TResult1, TResult2)>(DvlSql, FullSelectExpressionBuilder, resultIncludes,
            collectionIncludes);
    }

    public override ISkipTakable<(TResult1, TResult2, TResult3)> Select<TResult1, TResult2, TResult3>(
        DvlSqlMemberExpression<TResult1> result1, DvlSqlMemberExpression<TResult2> result2,
        DvlSqlMemberExpression<TResult3> result3)
    {
        var (includes, otherIncludes) = Includes.Values.PartitionByPredicate(v => v is { IsRoot: true, Depth: 0 });
        var resultIncludes = System.Exts.Extensions.Concat(AddSelectsWithIncludes(result1, includes),
            AddSelectsWithIncludes(result2, includes),
            AddSelectsWithIncludes(result3, includes)).ToArray();
        var collectionIncludes = otherIncludes.Where(inc => inc is { IsRoot: true, Depth: > 0 })
            // .GetEntityIncludes(
            //         typeof(TResult1),
            //         typeof(TResult2),
            //         typeof(TResult3))
            .ToArray();

        return new DbSetCacheExecutable<(TResult1, TResult2, TResult3)>(DvlSql,
            FullSelectExpressionBuilder, resultIncludes, collectionIncludes);
    }

    public override ISkipTakable<(TResult1, TResult2, TResult3, TResult4)>
        Select<TResult1, TResult2, TResult3, TResult4>(DvlSqlMemberExpression<TResult1> result1,
            DvlSqlMemberExpression<TResult2> result2, DvlSqlMemberExpression<TResult3> result3,
            DvlSqlMemberExpression<TResult4> result4)
    {
        var (includes, otherIncludes) = Includes.Values.PartitionByPredicate(v => v is { IsRoot: true, Depth: 0 });

        var resultIncludes = System.Exts.Extensions.Concat(AddSelectsWithIncludes(result1, includes),
            AddSelectsWithIncludes(result2, includes),
            AddSelectsWithIncludes(result3, includes),
            AddSelectsWithIncludes(result4, includes)).ToArray();
        var collectionIncludes = otherIncludes.Where(inc => inc is { IsRoot: true, Depth: > 0 })
            // .GetEntityIncludes(
            //         typeof(TResult1),
            //         typeof(TResult2),
            //         typeof(TResult3),
            //         typeof(TResult4))
            .ToArray();

        return new DbSetCacheExecutable<(TResult1, TResult2, TResult3, TResult4)>(DvlSql,
            FullSelectExpressionBuilder, resultIncludes, collectionIncludes);
    }

    public override ISkipTakable<(TResult1, TResult2, TResult3, TResult4, TResult5)> Select<TResult1, TResult2,
        TResult3,
        TResult4, TResult5>(DvlSqlMemberExpression<TResult1> result1,
        DvlSqlMemberExpression<TResult2> result2, DvlSqlMemberExpression<TResult3> result3,
        DvlSqlMemberExpression<TResult4> result4,
        DvlSqlMemberExpression<TResult5> result5)
    {
        var (includes, otherIncludes) = Includes.Values.PartitionByPredicate(v => v is { IsRoot: true, Depth: 0 });

        var resultIncludes = System.Exts.Extensions.Concat(AddSelectsWithIncludes(result1, includes),
            AddSelectsWithIncludes(result2, includes),
            AddSelectsWithIncludes(result3, includes),
            AddSelectsWithIncludes(result4, includes),
            AddSelectsWithIncludes(result5, includes)).ToArray();
        var collectionIncludes = otherIncludes.Where(inc => inc is { IsRoot: true, Depth: > 0 })
            // .GetEntityIncludes(
            //         typeof(TResult1),
            //         typeof(TResult2),
            //         typeof(TResult3),
            //         typeof(TResult4),
            //         typeof(TResult5))
            .ToArray();

        return new DbSetCacheExecutable<(TResult1, TResult2, TResult3, TResult4, TResult5)>(DvlSql,
            FullSelectExpressionBuilder, resultIncludes, collectionIncludes);
    }

    public override IEntitySkipTakable<TEntity> ClearOrdering()
    {
        FullSelectExpressionBuilder.ClearOrdering();
        return this;
    }

    public override IEntitySkipTakable<TEntity> OrderBy<TKey>(DvlSqlMemberExpression<TKey> memberExpression,
        bool nullValuesFirst = false)
    {
        FullSelectExpressionBuilder.AddOrderBy(memberExpression, nullValuesFirst);
        return this;
    }

    public override IEntitySkipTakable<TEntity> OrderByDescending<TKey>(DvlSqlMemberExpression<TKey> memberExpression,
        bool nullValuesLast = true)
    {
        FullSelectExpressionBuilder.AddOrderByDescending(memberExpression, nullValuesLast);
        return this;
    }

    public override IEntitySkipTakable<TEntity> OrderBy<TKey>(DvlSqlGroupBySelectableExpression<TKey> memberExpression,
        bool nullValuesFirst = false)
    {
        FullSelectExpressionBuilder.AddOrderBy(memberExpression, nullValuesFirst);
        return this;
    }

    public override IEntitySkipTakable<TEntity> OrderByDescending<TKey>(
        DvlSqlGroupBySelectableExpression<TKey> memberExpression, bool nullValuesLast = true)
    {
        FullSelectExpressionBuilder.AddOrderByDescending(memberExpression, nullValuesLast);
        return this;
    }
}