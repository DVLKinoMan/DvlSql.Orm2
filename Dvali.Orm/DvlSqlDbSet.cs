using DvlSql.Expressions;
using System.Data;
using System.Linq.Expressions;
using Dvali.Orm.Implementation;

namespace Dvali.Orm;

public abstract class DvlSqlDbSet(IDvlSql sql)
{
    protected IDvlSql DvlSql { get; set; } = sql;
}

public abstract class DvlSqlDbSet<T>(IDvlSql sql)
    : DvlSqlDbSet(sql), IDvlQueryable<T>
    where T : DvlSqlEntityBase
{
    public abstract ISelectable<T> Where(DvlSqlBinaryExpression binaryExpression);

    public abstract IDvlQueryableWithoutAlias<TInner> ThenJoin<TInner>(IDvlQueryableWithoutAlias<TInner> dbSet,
        out DvlEntityWrapper<TInner> innerDbSet) where TInner : DvlSqlEntityBase;

    public abstract IDvlQueryableWithoutAlias<TInner> ThenJoin<TInner, TKey>(IDvlQueryableWithoutAlias<TInner> dbSet,
        Func<DvlEntityWrapper<TInner>, DvlSqlComparisonExpression<TKey>> func,
        out DvlEntityWrapper<TInner> innerEntityWrapper) where TInner : DvlSqlEntityBase;

    public abstract IDvlQueryableWithoutAlias<TInner> ThenJoin<TInner>(IAliasResult<TInner> innerDbSet)
        where TInner : DvlSqlEntityBase;

    public abstract IDvlQueryableWithoutAlias<TInner> Join<TOuter, TInner>(DvlEntityWrapper<TOuter> firstEntityWrapper,
        IDvlQueryableWithoutAlias<TInner> secondDbSet, out DvlEntityWrapper<TInner> innerEntityWrapper)
        where TOuter : DvlSqlEntityBase where TInner : DvlSqlEntityBase;

    public abstract IDvlQueryableWithoutAlias<TInner> Join<TOuter, TInner, TKey>(
        DvlEntityWrapper<TOuter> outerEntityWrapper,
        IDvlQueryableWithoutAlias<TInner> secondDbSet,
        Func<DvlEntityWrapper<TOuter>, DvlEntityWrapper<TInner>, DvlSqlComparisonExpression<TKey>> func,
        out DvlEntityWrapper<TInner> innerEntityWrapper)
        where TOuter : DvlSqlEntityBase where TInner : DvlSqlEntityBase;

    public abstract IDvlQueryableWithoutAlias<TInner> Join<TOuter, TInner, TKey>(
        DvlEntityWrapper<TOuter> outerEntityWrapper,
        IDvlQueryableWithoutAlias<TInner> innerDbSet,
        Func<DvlEntityWrapper<TOuter>, DvlSqlMemberExpression<TKey>> outerSelector,
        Func<DvlEntityWrapper<TInner>, DvlSqlMemberExpression<TKey>> innerSelector,
        out DvlEntityWrapper<TInner> innerEntityWrapper)
        where TOuter : DvlSqlEntityBase where TInner : DvlSqlEntityBase;

    public abstract IDvlQueryableWithoutAlias<TInner> ThenLeftJoin<TInner>(IDvlQueryableWithoutAlias<TInner> dbSet,
        out DvlEntityWrapper<TInner> innerDbSet) where TInner : DvlSqlEntityBase;

    public abstract IDvlQueryableWithoutAlias<TInner> ThenLeftJoin<TInner, TKey>(
        IDvlQueryableWithoutAlias<TInner> dbSet, Func<DvlEntityWrapper<TInner>, DvlSqlComparisonExpression<TKey>> func,
        out DvlEntityWrapper<TInner> innerEntityWrapper) where TInner : DvlSqlEntityBase;

    public abstract IDvlQueryableWithoutAlias<TInner> ThenLeftJoin<TInner>(IAliasResult<TInner> innerDbSet)
        where TInner : DvlSqlEntityBase;

    public abstract IDvlQueryableWithoutAlias<TInner> LeftJoin<TOuter, TInner>(
        DvlEntityWrapper<TOuter> firstEntityWrapper,
        IDvlQueryableWithoutAlias<TInner> secondDbSet, out DvlEntityWrapper<TInner> innerEntityWrapper)
        where TOuter : DvlSqlEntityBase where TInner : DvlSqlEntityBase;

    public abstract IDvlQueryableWithoutAlias<TInner> LeftJoin<TOuter, TInner, TKey>(
        DvlEntityWrapper<TOuter> outerEntityWrapper,
        IDvlQueryableWithoutAlias<TInner> secondDbSet,
        Func<DvlEntityWrapper<TOuter>, DvlEntityWrapper<TInner>, DvlSqlComparisonExpression<TKey>> func,
        out DvlEntityWrapper<TInner> innerEntityWrapper)
        where TOuter : DvlSqlEntityBase where TInner : DvlSqlEntityBase;

    public abstract IDvlQueryableWithoutAlias<TInner> LeftJoin<TOuter, TInner, TKey>(
        DvlEntityWrapper<TOuter> outerEntityWrapper,
        IDvlQueryableWithoutAlias<TInner> innerDbSet,
        Func<DvlEntityWrapper<TOuter>, DvlSqlMemberExpression<TKey>> outerSelector,
        Func<DvlEntityWrapper<TInner>, DvlSqlMemberExpression<TKey>> innerSelector,
        out DvlEntityWrapper<TInner> innerEntityWrapper)
        where TOuter : DvlSqlEntityBase where TInner : DvlSqlEntityBase;

    public abstract IDvlQueryableWithoutAlias<TInner> ThenRightJoin<TInner>(IDvlQueryableWithoutAlias<TInner> dbSet,
        out DvlEntityWrapper<TInner> innerDbSet) where TInner : DvlSqlEntityBase;

    public abstract IDvlQueryableWithoutAlias<TInner> ThenRightJoin<TInner, TKey>(
        IDvlQueryableWithoutAlias<TInner> dbSet, Func<DvlEntityWrapper<TInner>, DvlSqlComparisonExpression<TKey>> func,
        out DvlEntityWrapper<TInner> innerEntityWrapper) where TInner : DvlSqlEntityBase;

    public abstract IDvlQueryableWithoutAlias<TInner> ThenRightJoin<TInner>(IAliasResult<TInner> innerDbSet)
        where TInner : DvlSqlEntityBase;

    public abstract IDvlQueryableWithoutAlias<TInner> RightJoin<TOuter, TInner>(
        DvlEntityWrapper<TOuter> firstEntityWrapper,
        IDvlQueryableWithoutAlias<TInner> secondDbSet, out DvlEntityWrapper<TInner> innerEntityWrapper)
        where TOuter : DvlSqlEntityBase where TInner : DvlSqlEntityBase;

    public abstract IDvlQueryableWithoutAlias<TInner> RightJoin<TOuter, TInner, TKey>(
        DvlEntityWrapper<TOuter> outerEntityWrapper,
        IDvlQueryableWithoutAlias<TInner> secondDbSet,
        Func<DvlEntityWrapper<TOuter>, DvlEntityWrapper<TInner>, DvlSqlComparisonExpression<TKey>> func,
        out DvlEntityWrapper<TInner> innerEntityWrapper)
        where TOuter : DvlSqlEntityBase where TInner : DvlSqlEntityBase;

    public abstract IDvlQueryableWithoutAlias<TInner> RightJoin<TOuter, TInner, TKey>(
        DvlEntityWrapper<TOuter> outerEntityWrapper,
        IDvlQueryableWithoutAlias<TInner> innerDbSet,
        Func<DvlEntityWrapper<TOuter>, DvlSqlMemberExpression<TKey>> outerSelector,
        Func<DvlEntityWrapper<TInner>, DvlSqlMemberExpression<TKey>> innerSelector,
        out DvlEntityWrapper<TInner> innerEntityWrapper)
        where TOuter : DvlSqlEntityBase where TInner : DvlSqlEntityBase;

    public abstract IAliasResult<T> As(out DvlEntityWrapper<T> entity);

    public abstract IEntityExecutable<T> Take(Range range);

    public abstract IEntityExecutable<T> Take(int count);

    public abstract Task<List<TDto?>> ToListAsync<TDto>(int? timeout = null,
        CommandBehavior behavior = CommandBehavior.Default,
        CancellationToken token = default) where TDto : DvlQueryDtoBase<T>;

    public abstract Task<List<TDto?>> ToListAsync<TDto>(DvlSqlBinaryExpression binaryExpression, int? timeout = null,
        CommandBehavior behavior = CommandBehavior.Default, CancellationToken token = default)
        where TDto : DvlQueryDtoBase<T>;

    public abstract Task<TDto?> FirstOrDefaultAsync<TDto>(int? timeout = null, CancellationToken token = default)
        where TDto : DvlQueryDtoBase<T>;

    public abstract Task<TDto?> FirstOrDefaultAsync<TDto>(DvlSqlBinaryExpression binaryExpression, int? timeout = null,
        CancellationToken token = default) where TDto : DvlQueryDtoBase<T>;

    public abstract Task<TDto> FirstAsync<TDto>(int? timeout = null, CancellationToken token = default)
        where TDto : DvlQueryDtoBase<T>;

    public abstract Task<TDto> FirstAsync<TDto>(DvlSqlBinaryExpression binaryExpression, int? timeout = null,
        CancellationToken token = default) where TDto : DvlQueryDtoBase<T>;

    public abstract IEntityTakeable<T> Skip(int offsetRows, int? nextFetchRows = null);

    public abstract Task<int> CountAsync(CancellationToken token = default);

    public abstract Task<bool> AnyAsync(int? timeout = null, CancellationToken token = default);

    public abstract Task<bool> AnyAsync(DvlSqlBinaryExpression binaryExpression, int? timeout = null,
        CancellationToken token = default);

    public abstract Task<bool> AllAsync(DvlSqlBinaryExpression binaryExpression, int? timeout = null,
        CancellationToken token = default);

    public abstract Task<T?> FirstOrDefaultAsync(int? timeout = null, CancellationToken token = default);

    public abstract Task<T?> FirstOrDefaultAsync(DvlSqlBinaryExpression binaryExpression, int? timeout = null,
        CancellationToken token = default);

    public abstract Task<T> FirstAsync(int? timeout = null, CancellationToken token = default);

    public abstract Task<T> FirstAsync(DvlSqlBinaryExpression binaryExpression, int? timeout = null,
        CancellationToken token = default);

    public abstract Task<List<T?>> ToListAsync(int? timeout = null,
        CommandBehavior behavior = CommandBehavior.Default,
        CancellationToken token = default);

    public abstract Task<List<T?>> ToListAsync(DvlSqlBinaryExpression binaryExpression, int? timeout = null,
        CommandBehavior behavior = CommandBehavior.Default, CancellationToken token = default);

    public abstract ISkipTakable<TResult> Select<TResult>(DvlSqlMemberExpression<TResult> result);

    public abstract ISkipTakable<(TResult1, TResult2)> Select<TResult1, TResult2>(
        DvlSqlMemberExpression<TResult1> result1,
        DvlSqlMemberExpression<TResult2> result2);

    public abstract ISkipTakable<(TResult1, TResult2, TResult3)> Select<TResult1, TResult2, TResult3>(
        DvlSqlMemberExpression<TResult1> result1, DvlSqlMemberExpression<TResult2> result2,
        DvlSqlMemberExpression<TResult3> result3);

    public abstract ISkipTakable<(TResult1, TResult2, TResult3, TResult4)>
        Select<TResult1, TResult2, TResult3, TResult4>(
            DvlSqlMemberExpression<TResult1> result1,
            DvlSqlMemberExpression<TResult2> result2, DvlSqlMemberExpression<TResult3> result3,
            DvlSqlMemberExpression<TResult4> result4);

    public abstract ISkipTakable<(TResult1, TResult2, TResult3, TResult4, TResult5)> Select<TResult1, TResult2,
        TResult3,
        TResult4, TResult5>(DvlSqlMemberExpression<TResult1> result1,
        DvlSqlMemberExpression<TResult2> result2, DvlSqlMemberExpression<TResult3> result3,
        DvlSqlMemberExpression<TResult4> result4,
        DvlSqlMemberExpression<TResult5> result5);

    public abstract IEntitySkipTakable<T> ClearOrdering();

    public abstract IEntitySkipTakable<T> OrderByDescending<TKey>(DvlSqlMemberExpression<TKey> memberExpression,
        bool nullValuesLast = true);

    public abstract IEntitySkipTakable<T> OrderBy<TKey>(
        DvlSqlGroupBySelectableExpression<TKey> memberExpression, bool nullValuesFirst = false);

    public abstract IEntitySkipTakable<T> OrderByDescending<TKey>(
        DvlSqlGroupBySelectableExpression<TKey> memberExpression,
        bool nullValuesLast = true);

    public abstract IEntitySkipTakable<T> OrderBy<TKey>(DvlSqlMemberExpression<TKey> memberExpression,
        bool nullValuesFirst = false);

    public abstract IThenIncludable<T, TThen> Include<TThen>(Expression<Func<T, TThen>> propertyExpression)
        where TThen : DvlSqlEntityBase;

    public abstract IThenIncludable<T, TThen> Include<TThen>(Expression<Func<T, TThen?>> propertyExpression,
        out DvlEntityWrapper<TThen>? entityWrapper) where TThen : DvlSqlEntityBase;

    public abstract IThenIncludable<T, TThen> Include<TThen>(Expression<Func<T, IEnumerable<TThen>>> propertyExpression)
        where TThen : DvlSqlEntityBase;

    public abstract List<Include> GetRootIncludes();

    public abstract IGroupingPrimitive<T> GroupBy(DvlSqlMemberExpression<Guid> member,
        out DvlSqlGroupByMemberExpressionGuid groupMemberExpression);
    
    public abstract IGroupingPrimitive<T> GroupBy(DvlSqlMemberExpression<int> member,
        out DvlSqlGroupByMemberExpressionInt groupMemberExpression);

    public abstract IGroupingPrimitive<T> GroupBy(DvlSqlMemberExpression<long> member,
        out DvlSqlGroupByMemberExpressionLong groupMemberExpression);

    public abstract IGroupingPrimitive<T> GroupBy(DvlSqlMemberExpression<string> member,
        out DvlSqlGroupByMemberExpressionString groupMemberExpression);

    public abstract IGroupingPrimitive<T> GroupBy(DvlSqlMemberExpression<double> member,
        out DvlSqlGroupByMemberExpressionDouble groupMemberExpression);

    public abstract IGroupingPrimitive<T> GroupBy(DvlSqlMemberExpression<bool> member,
        out DvlSqlGroupByMemberExpressionBool groupMemberExpression);

    public abstract IGroupingPrimitive<T> GroupBy(DvlSqlMemberExpression<byte> member,
        out DvlSqlGroupByMemberExpressionByte groupMemberExpression);

    public abstract IGroupingPrimitive<T> GroupBy(DvlSqlMemberExpression<DateTime> member,
        out DvlSqlGroupByMemberExpressionDateTime groupMemberExpression);

    public abstract IGroupingPrimitive<T> GroupBy(DvlSqlMemberExpression<Guid?> member,
        out DvlSqlGroupByMemberExpressionGuid groupMemberExpression);
    
    public abstract IGroupingPrimitive<T> GroupBy(DvlSqlMemberExpression<int?> member,
        out DvlSqlGroupByMemberExpressionInt groupMemberExpression);

    public abstract IGroupingPrimitive<T> GroupBy(DvlSqlMemberExpression<long?> member,
        out DvlSqlGroupByMemberExpressionLong groupMemberExpression);

    public abstract IGroupingPrimitive<T> GroupBy(DvlSqlMemberExpression<double?> member,
        out DvlSqlGroupByMemberExpressionDouble groupMemberExpression);

    public abstract IGroupingPrimitive<T> GroupBy(DvlSqlMemberExpression<bool?> member,
        out DvlSqlGroupByMemberExpressionBool groupMemberExpression);

    public abstract IGroupingPrimitive<T> GroupBy(DvlSqlMemberExpression<byte?> member,
        out DvlSqlGroupByMemberExpressionByte groupMemberExpression);

    public abstract IGroupingPrimitive<T> GroupBy(DvlSqlMemberExpression<DateTime?> member,
        out DvlSqlGroupByMemberExpressionDateTime groupMemberExpression);

    public abstract IIncludeGrouping<TKey> GroupBy<TKey>(DvlEntityWrapper<TKey> wrapper) where TKey : DvlSqlEntityBase;
    public abstract IIncludeExecutable<T> Add(T value);
    public abstract IIncludeExecutable<T> AddRange(IEnumerable<T> values);
    public abstract IIncludeExecutable<T> Add<TDto>(TDto value) where TDto : DvlCommandDtoBase<T>;
    public abstract IIncludeExecutable<T> AddRange<TDto>(IEnumerable<TDto> values) where TDto : DvlCommandDtoBase<T>;
    public abstract IAddRemoveExecutable AddWithIncludes<TDto>(TDto value) where TDto : DvlCommandDtoBaseIncludable<T>;

    public abstract IAddRemoveExecutable AddRangeWithIncludes<TDto>(IEnumerable<TDto> values)
        where TDto : DvlCommandDtoBaseIncludable<T>;

    public abstract IIncludeExecutable<T> Remove(T value);
    public abstract IIncludeExecutable<T> RemoveRange(IEnumerable<T> values);
    public abstract IIncludeExecutable<T> Remove(DvlSqlBinaryExpression binaryExpression);
    public abstract IIncludeExecutable<T> Remove<TDto>(TDto value) where TDto : DvlCommandDtoBase<T>;
    public abstract IIncludeExecutable<T> RemoveRange<TDto>(IEnumerable<TDto> values) where TDto : DvlCommandDtoBase<T>;

    public abstract IAddRemoveExecutable RemoveWithIncludes<TDto>(TDto value)
        where TDto : DvlCommandDtoBaseIncludable<T>;

    public abstract IAddRemoveExecutable RemoveRangeWithIncludes<TDto>(IEnumerable<TDto> value)
        where TDto : DvlCommandDtoBaseIncludable<T>;

    public abstract IUpdateIncludeExecutable<T> Update(T value);
    public abstract IUpdateIncludeExecutable<T> UpdateRange(IEnumerable<T> values);
    public abstract IUpdateSettable<T> Update(DvlSqlBinaryExpression binaryExpression);
    public abstract IUpdateIncludeExecutable<T> Update<TDto>(TDto value) where TDto : DvlCommandDtoBase<T>;

    public abstract IUpdateIncludeExecutable<T> UpdateRange<TDto>(IEnumerable<TDto> values)
        where TDto : DvlCommandDtoBase<T>;

    public abstract IAddRemoveExecutable UpdateWithIncludes<TDto>(TDto value)
        where TDto : DvlCommandDtoBaseIncludable<T>;

    public abstract IAddRemoveExecutable UpdateRangeWithIncludes<TDto>(IEnumerable<TDto> value)
        where TDto : DvlCommandDtoBaseIncludable<T>;
}