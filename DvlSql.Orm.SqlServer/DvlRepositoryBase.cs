using System.Reflection;
using DvlSql.Expressions;
using DvlSql.Orm.Extensions;

namespace DvlSql.Orm.SqlServer;

public class DvlRepositoryBase<TEntity>(DvlSqlDbContext context) : IDvlRepository<TEntity>
    where TEntity : DvlSqlEntityBase
{
    protected readonly DvlSqlDbContext Context = context;

    public async Task<List<object>> AddAsync(TEntity entity)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.Add(entity).ExecuteAsync();
    }

    public async Task<List<object>> AddAsync(TEntity entity,
        Func<IIncludeExecutable<TEntity>, IIncludeExecutable<TEntity>> includesFunc)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await includesFunc(dbSet.Add(entity)).ExecuteAsync();
    }

    public async Task<List<object>> AddRangeAsync(IEnumerable<TEntity> entities)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.AddRange(entities).ExecuteAsync();
    }

    public async Task<List<object>> AddRangeAsync(IEnumerable<TEntity> entities,
        Func<IIncludeExecutable<TEntity>, IIncludeExecutable<TEntity>> includesFunc)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await includesFunc(dbSet.AddRange(entities)).ExecuteAsync();
    }

    public async Task<List<object>> UpdateAsync(TEntity entity)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.Update(entity).ExecuteAsync();
    }

    public async Task<List<object>> UpdateRangeAsync(IEnumerable<TEntity> entities)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.UpdateRange(entities).ExecuteAsync();
    }

    public async Task<List<object>> RemoveAsync(TEntity entity)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.Remove(entity).ExecuteAsync();
    }

    public async Task<List<object>> RemoveRangeAsync(IEnumerable<TEntity> entities)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.RemoveRange(entities).ExecuteAsync();
    }

    public async Task<List<TEntity>> GetByQueryAsync(DvlQueryList query)
    {
        Dictionary<(PropertyInfo, PropertyInfo), object> wrappersDict = [];
        Dictionary<PropertyInfo, object> propertyWrappersDict = [];
        var dbSet = Context.GetDbSet<TEntity>();
        var nextJoins = GetNextJoins(query);

        var aliasResult = dbSet.As(out var entityWrapper);

        if (nextJoins.TryDequeue(out var nextJoin))
           aliasResult = (IAliasResult<TEntity>)ReflectionHelpers.CallGenericMethod(this,
                nameof(AddJoins),
                _ => true,
                [
                    typeof(TEntity), typeof(TEntity),
                    nextJoin.Inner.GetRealType(), nextJoins.Last().Outer!.GetRealType()
                ],
                aliasResult, entityWrapper, entityWrapper, null, nextJoin.Inner,
                propertyWrappersDict,
                wrappersDict,
                nextJoins)!;

        return await aliasResult.Where(GetWhere())
            .GroupBy(entityWrapper)
            .SelectKey()
            .OrderBy(new memberexpression query.OrderBy)
            .Skip(query.PageIndex*query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        static Queue<(PropertyInfo? Outer, PropertyInfo Inner)> GetNextJoins(DvlQueryList query)
        {
            var nextJoins = new Queue<(PropertyInfo? Outer, PropertyInfo Inner)>();
            var dictCache = new Dictionary<Type, IReadOnlyDictionary<string, PropertyInfo>>();
            var rootDict = GetDict(typeof(TEntity), dictCache);

            foreach (var filter in query.Filters.OrderBy(f => f.PropertyNames.Length))
            {
                if (filter.PropertyNames.Length < 2)
                    continue;

                // first hop from TEntity
                if (!rootDict.TryGetValue(filter.PropertyNames[0], out var outer))
                    throw new InvalidOperationException(
                        $"Property with the name: {filter.PropertyNames[0]} was not found");

                nextJoins.Enqueue((null, outer));

                for (int i = 1; i < filter.PropertyNames.Length; i++)
                {
                    var outerType = outer.GetRealType();
                    var dict = GetDict(outerType, dictCache);

                    if (!dict.TryGetValue(filter.PropertyNames[i], out var inner))
                        throw new InvalidOperationException(
                            $"Property with the name: {filter.PropertyNames[i]} was not found");

                    nextJoins.Enqueue((outer, inner));
                    outer = inner;
                }
            }

            return nextJoins;

            static IReadOnlyDictionary<string, PropertyInfo> GetDict(
                Type type,
                Dictionary<Type, IReadOnlyDictionary<string, PropertyInfo>> cache)
            {
                if (cache.TryGetValue(type, out var dict))
                    return dict;
                dict = PropertyHelpers.GetPropertyNamesDictionary(type);
                cache[type] = dict;
                return dict;
            }
        }

        DvlSqlBinaryExpression GetWhere()
        {
            if (query.Filters.Count == 0)
                return new DvlSqlBinaryEmptyExpression();

            throw new NotImplementedException();
        }
    }

    private IFilterable<TFilterable> AddJoins<TSelect, TOuter, TInner, TFilterable>(
        IDvlQueryableWithoutAlias<TSelect> select,
        DvlEntityWrapper<TEntity> entityWrapper,
        DvlEntityWrapper<TOuter> outerEntityWrapper,
        PropertyInfo? outerProperty,
        PropertyInfo innerProperty,
        Dictionary<PropertyInfo, object> propertyWrappersDict,
        Dictionary<(PropertyInfo?, PropertyInfo), object> wrappersDict,
        Queue<(PropertyInfo?, PropertyInfo)> nextJoins)
        where TOuter : DvlSqlEntityBase
        where TInner : DvlSqlEntityBase
        where TFilterable : DvlSqlEntityBase
        where TSelect : DvlSqlEntityBase
    {
        var dbSet = Context.GetDbSet<TInner>();
        var dictKey = (outerProperty, innerProperty);
        if (!wrappersDict.ContainsKey(dictKey))
        {
            var result = select.LeftJoin(outerEntityWrapper, dbSet, out var innerEntityWrapper);
            wrappersDict[dictKey] = innerEntityWrapper;
            propertyWrappersDict[innerProperty] = innerEntityWrapper;

            if (!nextJoins.TryDequeue(out var nextJoin))
                return (IFilterable<TFilterable>)result;

            var (nextJoinOuterProp, nextJoinInnerProp) = nextJoin;

            return (IFilterable<TFilterable>)ReflectionHelpers.CallGenericMethod(this,
                nameof(AddJoins),
                _ => true,
                [
                    typeof(TInner), nextJoinOuterProp?.GetRealType() ?? typeof(TEntity),
                    nextJoinInnerProp.GetRealType(), typeof(TFilterable)
                ],
                result, entityWrapper, innerEntityWrapper, nextJoinOuterProp, nextJoinInnerProp, propertyWrappersDict,
                wrappersDict,
                nextJoins)!;
        }
        else
        {
            if (!nextJoins.TryDequeue(out var nextJoin))
                return (IFilterable<TFilterable>)select;

            var (nextJoinOuterProp, nextJoinInnerProp) = nextJoin;

            return (IFilterable<TFilterable>)ReflectionHelpers.CallGenericMethod(this,
                nameof(AddJoins),
                _ => true,
                [
                    typeof(TSelect), nextJoinOuterProp?.GetRealType() ?? typeof(TEntity),
                    nextJoinInnerProp.GetRealType(), typeof(TFilterable)
                ],
                select, entityWrapper,
                nextJoinOuterProp == null ? entityWrapper : propertyWrappersDict[nextJoinOuterProp],
                nextJoinOuterProp,
                nextJoinInnerProp,
                propertyWrappersDict, wrappersDict,
                nextJoins)!;
        }
    }
}

public class DvlRepositoryBase<T, TId>(DvlSqlDbContext context) : DvlRepositoryBase<T>(context), IDvlRepository<T, TId>
    where T : DvlSqlEntityBase<TId>
{
    public async Task<T> GetByIdAsync(TId id)
    {
        var dbSet = Context.GetDbSet<T>();

        return await dbSet.As(out var set)
            .Where(GetBinaryExpression(set))
            .FirstAsync();

        DvlSqlBinaryExpression GetBinaryExpression(DvlEntityWrapper<T> entityWrapper)
            => id switch
            {
                int intId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionInt)! == intId,
                string stringId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionString)! == stringId,
                long longId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionLong)! == longId,
                _ => throw new NotImplementedException()
            };
    }

    public async Task<List<T?>> GetByIdsAsync(IEnumerable<TId> ids)
    {
        var dbSet = Context.GetDbSet<T>();

        return await dbSet.As(out var set)
            .Where(set.InExp(s => s.Id, ids.ToArray()))
            .ToListAsync();
    }

    public async Task<T?> GetByIdOrDefaultAsync(TId id)
    {
        var dbSet = Context.GetDbSet<T>();

        return await dbSet.As(out var set)
            .Where(GetBinaryExpression(set))
            .FirstOrDefaultAsync();

        DvlSqlBinaryExpression GetBinaryExpression(DvlEntityWrapper<T> entityWrapper)
            => id switch
            {
                int intId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionInt)! == intId,
                string stringId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionString)! == stringId,
                long longId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionLong)! == longId,
                _ => throw new NotImplementedException()
            };
    }

    public async Task<T> GetByIdAsync(TId id, Func<IIncludable<T>, IIncludable<T>> includesFunc)
    {
        var dbSet = Context.GetDbSet<T>();

        return await includesFunc(dbSet.As(out var set))
            .Where(GetBinaryExpression(set))
            .FirstAsync();

        DvlSqlBinaryExpression GetBinaryExpression(DvlEntityWrapper<T> entityWrapper)
            => id switch
            {
                int intId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionInt)! == intId,
                string stringId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionString)! == stringId,
                long longId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionLong)! == longId,
                _ => throw new NotImplementedException()
            };
    }

    public async Task<List<T?>> GetByIdsAsync(IEnumerable<TId> ids, Func<IIncludable<T>, IIncludable<T>> includesFunc)
    {
        var dbSet = Context.GetDbSet<T>();

        return await includesFunc(dbSet.As(out var set))
            .Where(set.InExp(s => s.Id, ids.ToArray()))
            .ToListAsync();
    }

    public async Task<T?> GetByIdOrDefaultAsync(TId id, Func<IIncludable<T>, IIncludable<T>> includesFunc)
    {
        var dbSet = Context.GetDbSet<T>();

        return await includesFunc(dbSet.As(out var set))
            .Where(GetBinaryExpression(set))
            .FirstOrDefaultAsync();

        DvlSqlBinaryExpression GetBinaryExpression(DvlEntityWrapper<T> entityWrapper)
            => id switch
            {
                int intId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionInt)! == intId,
                string stringId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionString)! == stringId,
                long longId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionLong)! == longId,
                _ => throw new NotImplementedException()
            };
    }
}