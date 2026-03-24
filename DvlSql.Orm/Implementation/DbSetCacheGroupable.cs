using System.Linq.Expressions;
using System.Reflection;
using DvlSql.Expressions;
using DvlSql.Orm.Extensions;

namespace DvlSql.Orm.Implementation;

internal partial class DbSetCache<TEntity>
{
    public override IGroupingPrimitive<TEntity> GroupBy(DvlSqlMemberExpression<Guid> member,
        out DvlSqlGroupByMemberExpressionGuid groupMemberExpression)
    {
        FullSelectExpressionBuilder.AddGroupBy(member);
        groupMemberExpression = new(member.MemberName);

        return this;
    }
    
    public override IGroupingPrimitive<TEntity> GroupBy(DvlSqlMemberExpression<int> member,
        out DvlSqlGroupByMemberExpressionInt groupMemberExpression)
    {
        FullSelectExpressionBuilder.AddGroupBy(member);
        groupMemberExpression = new(member.MemberName);

        return this;
    }

    public override IGroupingPrimitive<TEntity> GroupBy(DvlSqlMemberExpression<long> member,
        out DvlSqlGroupByMemberExpressionLong groupMemberExpression)
    {
        FullSelectExpressionBuilder.AddGroupBy(member);
        groupMemberExpression = new(member.MemberName);

        return this;
    }

    public override IGroupingPrimitive<TEntity> GroupBy(DvlSqlMemberExpression<string> member,
        out DvlSqlGroupByMemberExpressionString groupMemberExpression)
    {
        FullSelectExpressionBuilder.AddGroupBy(member);
        groupMemberExpression = new(member.MemberName);

        return this;
    }

    public override IGroupingPrimitive<TEntity> GroupBy(DvlSqlMemberExpression<double> member,
        out DvlSqlGroupByMemberExpressionDouble groupMemberExpression)
    {
        FullSelectExpressionBuilder.AddGroupBy(member);
        groupMemberExpression = new(member.MemberName);

        return this;
    }

    public override IGroupingPrimitive<TEntity> GroupBy(DvlSqlMemberExpression<bool> member,
        out DvlSqlGroupByMemberExpressionBool groupMemberExpression)
    {
        FullSelectExpressionBuilder.AddGroupBy(member);
        groupMemberExpression = new(member.MemberName);

        return this;
    }

    public override IGroupingPrimitive<TEntity> GroupBy(DvlSqlMemberExpression<byte> member,
        out DvlSqlGroupByMemberExpressionByte groupMemberExpression)
    {
        FullSelectExpressionBuilder.AddGroupBy(member);
        groupMemberExpression = new(member.MemberName);

        return this;
    }

    public override IGroupingPrimitive<TEntity> GroupBy(DvlSqlMemberExpression<DateTime> member,
        out DvlSqlGroupByMemberExpressionDateTime groupMemberExpression)
    {
        FullSelectExpressionBuilder.AddGroupBy(member);
        groupMemberExpression = new(member.MemberName);

        return this;
    }
    
    public override IGroupingPrimitive<TEntity> GroupBy(DvlSqlMemberExpression<Guid?> member,
        out DvlSqlGroupByMemberExpressionGuid groupMemberExpression)
    {
        FullSelectExpressionBuilder.AddGroupBy(member);
        groupMemberExpression = new(member.MemberName);

        return this;
    }

    public override IGroupingPrimitive<TEntity> GroupBy(DvlSqlMemberExpression<int?> member,
        out DvlSqlGroupByMemberExpressionInt groupMemberExpression)
    {
        FullSelectExpressionBuilder.AddGroupBy(member);
        groupMemberExpression = new(member.MemberName);

        return this;
    }

    public override IGroupingPrimitive<TEntity> GroupBy(DvlSqlMemberExpression<long?> member,
        out DvlSqlGroupByMemberExpressionLong groupMemberExpression)
    {
        FullSelectExpressionBuilder.AddGroupBy(member);
        groupMemberExpression = new(member.MemberName);

        return this;
    }

    public override IGroupingPrimitive<TEntity> GroupBy(DvlSqlMemberExpression<double?> member,
        out DvlSqlGroupByMemberExpressionDouble groupMemberExpression)
    {
        FullSelectExpressionBuilder.AddGroupBy(member);
        groupMemberExpression = new(member.MemberName);

        return this;
    }

    public override IGroupingPrimitive<TEntity> GroupBy(DvlSqlMemberExpression<bool?> member,
        out DvlSqlGroupByMemberExpressionBool groupMemberExpression)
    {
        FullSelectExpressionBuilder.AddGroupBy(member);
        groupMemberExpression = new(member.MemberName);

        return this;
    }

    public override IGroupingPrimitive<TEntity> GroupBy(DvlSqlMemberExpression<byte?> member,
        out DvlSqlGroupByMemberExpressionByte groupMemberExpression)
    {
        FullSelectExpressionBuilder.AddGroupBy(member);
        groupMemberExpression = new(member.MemberName);

        return this;
    }

    public override IGroupingPrimitive<TEntity> GroupBy(DvlSqlMemberExpression<DateTime?> member,
        out DvlSqlGroupByMemberExpressionDateTime groupMemberExpression)
    {
        FullSelectExpressionBuilder.AddGroupBy(member);
        groupMemberExpression = new(member.MemberName);

        return this;
    }

    public override IIncludeGrouping<TKey> GroupBy<TKey>(DvlEntityWrapper<TKey> wrapper)
    {
        FullSelectExpressionBuilder.AddGroupBy(wrapper);
        ClearIncludes();

        return new DbSetCache<TKey>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper, FullSelectExpressionBuilder,
            wrapper,
            Includes);
    }

    public IGroupingPrimitiveSelectable<TEntity> Having(DvlSqlGroupByBinaryExpression binaryExpression)
    {
        FullSelectExpressionBuilder.AddGroupByHaving(binaryExpression);

        return this;
    }

    public ISkipTakable<TResult> Select<TResult>(DvlSqlGroupBySelectableExpression<TResult> result)
    {
        FullSelectExpressionBuilder.AddSelect(result);

        return new DbSetCacheExecutable<TResult>(DvlSql, FullSelectExpressionBuilder);
    }

    public ISkipTakable<(TResult1, TResult2)> Select<TResult1, TResult2>(
        DvlSqlGroupBySelectableExpression<TResult1> result1,
        DvlSqlGroupBySelectableExpression<TResult2> result2)
    {
        FullSelectExpressionBuilder.AddSelect(result1, result2);

        return new DbSetCacheExecutable<(TResult1, TResult2)>(DvlSql, FullSelectExpressionBuilder);
    }

    public ISkipTakable<(TResult1, TResult2, TResult3)> Select<TResult1, TResult2, TResult3>(
        DvlSqlGroupBySelectableExpression<TResult1> result1,
        DvlSqlGroupBySelectableExpression<TResult2> result2, DvlSqlGroupBySelectableExpression<TResult3> result3)
    {
        FullSelectExpressionBuilder.AddSelect(result1, result2, result3);

        return new DbSetCacheExecutable<(TResult1, TResult2, TResult3)>(DvlSql, FullSelectExpressionBuilder);
    }

    public ISkipTakable<(TResult1, TResult2, TResult3, TResult4)> Select<TResult1, TResult2, TResult3, TResult4>(
        DvlSqlGroupBySelectableExpression<TResult1> result1,
        DvlSqlGroupBySelectableExpression<TResult2> result2, DvlSqlGroupBySelectableExpression<TResult3> result3,
        DvlSqlGroupBySelectableExpression<TResult4> result4)
    {
        FullSelectExpressionBuilder.AddSelect(result1, result2, result3, result4);

        return new DbSetCacheExecutable<(TResult1, TResult2, TResult3, TResult4)>(DvlSql, FullSelectExpressionBuilder);
    }

    public ISkipTakable<(TResult1, TResult2, TResult3, TResult4, TResult5)> Select<TResult1, TResult2, TResult3,
        TResult4,
        TResult5>(DvlSqlGroupBySelectableExpression<TResult1> result1,
        DvlSqlGroupBySelectableExpression<TResult2> result2, DvlSqlGroupBySelectableExpression<TResult3> result3,
        DvlSqlGroupBySelectableExpression<TResult4> result4, DvlSqlGroupBySelectableExpression<TResult5> result5)
    {
        FullSelectExpressionBuilder.AddSelect(result1, result2, result3, result4, result5);

        return new DbSetCacheExecutable<(TResult1, TResult2, TResult3, TResult4, TResult5)>(DvlSql,
            FullSelectExpressionBuilder);
    }

    public IEntitySkipTakable<TEntity> SelectKey()
    {
        FullSelectExpressionBuilder.AddSelect(CurrentEntityWrapper);

        var secondaryIncludes = Includes.Values.Where(inc => inc is { IsRoot: true, Depth: > 0 }).ToArray();

        return new DbSetCacheEntityExecutable<TEntity>(DvlSql, DvlSqlCache, FullSelectExpressionBuilder,
            CurrentEntityWrapper,
            secondaryIncludes: secondaryIncludes);
    }

    public ISkipTakable<(TEntity, TResult)> SelectWithKey<TResult>(DvlSqlGroupBySelectableExpression<TResult> result)
    {
        FullSelectExpressionBuilder.AddSelect(CurrentEntityWrapper);
        FullSelectExpressionBuilder.AddSelect(result);

        var secondaryIncludes = Includes.Values.Where(inc => inc is { IsRoot: true, Depth: > 0 }).ToArray();

        return new DbSetCacheExecutable<(TEntity, TResult)>(DvlSql, FullSelectExpressionBuilder,
            secondaryIncludes: secondaryIncludes);
    }

    public ISkipTakable<(TEntity, TResult1, TResult2)> SelectWithKey<TResult1, TResult2>(
        DvlSqlGroupBySelectableExpression<TResult1> result1,
        DvlSqlGroupBySelectableExpression<TResult2> result2)
    {
        FullSelectExpressionBuilder.AddSelect(CurrentEntityWrapper);
        FullSelectExpressionBuilder.AddSelect(result1, result2);

        var secondaryIncludes = Includes.Values.Where(inc => inc is { IsRoot: true, Depth: > 0 }).ToArray();

        return new DbSetCacheExecutable<(TEntity, TResult1, TResult2)>(DvlSql, FullSelectExpressionBuilder,
            secondaryIncludes: secondaryIncludes);
    }

    public ISkipTakable<(TEntity, TResult1, TResult2, TResult3)> SelectWithKey<TResult1, TResult2, TResult3>(
        DvlSqlGroupBySelectableExpression<TResult1> result1,
        DvlSqlGroupBySelectableExpression<TResult2> result2, DvlSqlGroupBySelectableExpression<TResult3> result3)
    {
        FullSelectExpressionBuilder.AddSelect(CurrentEntityWrapper);
        FullSelectExpressionBuilder.AddSelect(result1, result2, result3);

        var secondaryIncludes = Includes.Values.Where(inc => inc is { IsRoot: true, Depth: > 0 }).ToArray();

        return new DbSetCacheExecutable<(TEntity, TResult1, TResult2, TResult3)>(DvlSql, FullSelectExpressionBuilder,
            secondaryIncludes: secondaryIncludes);
    }

    public ISkipTakable<(TEntity, TResult1, TResult2, TResult3, TResult4)> SelectWithKey<TResult1, TResult2, TResult3,
        TResult4>(DvlSqlGroupBySelectableExpression<TResult1> result1,
        DvlSqlGroupBySelectableExpression<TResult2> result2, DvlSqlGroupBySelectableExpression<TResult3> result3,
        DvlSqlGroupBySelectableExpression<TResult4> result4)
    {
        FullSelectExpressionBuilder.AddSelect(CurrentEntityWrapper);
        FullSelectExpressionBuilder.AddSelect(result1, result2, result3, result4);

        var secondaryIncludes = Includes.Values.Where(inc => inc is { IsRoot: true, Depth: > 0 }).ToArray();

        return new DbSetCacheExecutable<(TEntity, TResult1, TResult2, TResult3, TResult4)>(DvlSql,
            FullSelectExpressionBuilder,
            secondaryIncludes: secondaryIncludes);
    }

    public ISkipTakable<(TEntity, TResult1, TResult2, TResult3, TResult4, TResult5)> SelectWithKey<TResult1, TResult2,
        TResult3, TResult4, TResult5>(DvlSqlGroupBySelectableExpression<TResult1> result1,
        DvlSqlGroupBySelectableExpression<TResult2> result2, DvlSqlGroupBySelectableExpression<TResult3> result3,
        DvlSqlGroupBySelectableExpression<TResult4> result4, DvlSqlGroupBySelectableExpression<TResult5> result5)
    {
        FullSelectExpressionBuilder.AddSelect(CurrentEntityWrapper);
        FullSelectExpressionBuilder.AddSelect(result1, result2, result3, result4, result5);

        var secondaryIncludes = Includes.Values.Where(inc => inc is { IsRoot: true, Depth: > 0 }).ToArray();

        return new DbSetCacheExecutable<(TEntity, TResult1, TResult2, TResult3, TResult4, TResult5)>(DvlSql,
            FullSelectExpressionBuilder,
            secondaryIncludes: secondaryIncludes);
    }

    IThenIncludeGrouping<TEntity, TThen> IIncludeGrouping<TEntity>.Include<TThen>(
        Expression<Func<TEntity, TThen>> propertyExpression)
    {
        var propInfo = PropertyHelpers.GetPropertyInfo(propertyExpression);

        return IncludeProperty<TThen>(propInfo);
    }

    private IThenIncludeGrouping<TEntity, TThen> IncludeProperty<TThen>(PropertyInfo propInfo)
        where TThen : DvlSqlEntityBase
    {
        var genericEntityWrapper = DvlEntityWrapper<TThen>.Create(NameProvider);
        var entityWrapper = genericEntityWrapper.GetStruct();
        Includes.TryAdd(propInfo.Name,
            new Include(propInfo, entityWrapper, true, 1, nameProvider: NameProvider.GetNew(), dtoMapper: DtoMapper,
                cache: DvlSqlCache));
        LastIncludedKey = propInfo.Name;

        return new DbSetCacheGroupThenIncludable<TEntity, TThen>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper,
            entityWrapper, Includes,
            LastIncludedKey,
            FullSelectExpressionBuilder,
            CurrentEntityWrapper);
    }

    IThenIncludeGrouping<TEntity, TThen> IIncludeGrouping<TEntity>.Include<TThen>(
        Expression<Func<TEntity, IEnumerable<TThen>>> propertyExpression)
    {
        var propInfo = PropertyHelpers.GetPropertyInfo(propertyExpression);

        return CollectionIncludeProperty<TThen>(propInfo);
    }

    private DbSetCacheGroupThenIncludable<TEntity, TThen> CollectionIncludeProperty<TThen>(PropertyInfo propInfo)
        where TThen : DvlSqlEntityBase
    {
        var genericEntityWrapper = DvlEntityWrapper<TThen>.Create(NameProvider);
        var entityWrapper = genericEntityWrapper.GetStruct();
        AddCollectionInclude(propInfo, entityWrapper);

        return new DbSetCacheGroupThenIncludable<TEntity, TThen>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper,
            entityWrapper, Includes,
            LastIncludedKey!,
            FullSelectExpressionBuilder,
            CurrentEntityWrapper);
    }

    public IIncludeGrouping<TEntity> Include(string include)
    {
        var props = include.Split('/');

        var lastProp = typeof(TEntity).GetProperty(props[0])
                       ?? throw new InvalidOperationException($"Property {props[0]} does not exist");
        var lastType = lastProp.GetRealType();
        object thenIncludeGrouping;

        if (TypeHelpers.IsIEnumerable(lastProp.PropertyType))
            thenIncludeGrouping = ReflectionHelpers.CallGenericMethod(
                this,
                nameof(CollectionIncludeProperty),
                _ => true,
                [lastType],
                lastProp)!;
        else
            thenIncludeGrouping = ReflectionHelpers.CallGenericMethod(
                this,
                nameof(IncludeProperty),
                _ => true,
                [lastType],
                lastProp)!;

        for (int i = 1; i < props.Length; i++)
        {
            var constructedType = typeof(DbSetCacheGroupThenIncludable<,>).MakeGenericType(typeof(TEntity), lastType);

            lastProp = lastType.GetProperty(props[i])
                       ?? throw new InvalidOperationException($"Property {props[i]} does not exist");
            lastType = lastProp.GetRealType();

            if (TypeHelpers.IsIEnumerable(lastProp.PropertyType))
                thenIncludeGrouping = ReflectionHelpers.CallGenericMethod(
                    thenIncludeGrouping,
                    constructedType,
                    nameof(DbSetCacheGroupThenIncludable<DvlSqlEntityBase, DvlSqlEntityBase>
                        .ThenCollectionIncludeProperty),
                    _ => true,
                    [lastType],
                    lastProp)!;
            else
                thenIncludeGrouping = ReflectionHelpers.CallGenericMethod(
                    thenIncludeGrouping,
                    constructedType,
                    nameof(DbSetCacheGroupThenIncludable<DvlSqlEntityBase, DvlSqlEntityBase>.ThenIncludeProperty),
                    _ => true,
                    [lastType],
                    lastProp)!;
        }

        return (IIncludeGrouping<TEntity>)thenIncludeGrouping;
    }
}

internal class DbSetCacheGroupThenIncludable<T1, T2>(
    IDvlSql sql,
    IDvlSqlCache cache,
    INameProvider nameProvider,
    DvlSqlDbContextOptions options,
    IDtoMapper dtoMapper,
    DvlEntityWrapper includeEntityWrapper,
    Dictionary<string, Include> includes,
    string lastIncludedKey,
    IFullSelectExpressionBuilder? expressionBuilder = null,
    DvlEntityWrapper<T1>? entityWrapper = null)
    : DbSetCache<T1>(sql, cache, nameProvider, options, dtoMapper, expressionBuilder, entityWrapper, includes,
            lastIncludedKey),
        IThenIncludeGrouping<T1, T2>
    where T1 : DvlSqlEntityBase
    where T2 : DvlSqlEntityBase
{
    private readonly DvlEntityWrapper _includeEntityWrapper = typeof(T2) != includeEntityWrapper.Type
        ? throw new InvalidOperationException($"Included entity types do not match to {typeof(T2).Name}")
        : includeEntityWrapper;

    public IThenIncludeGrouping<T1, TThen> ThenInclude<TThen>(Expression<Func<T2, TThen>> propertyExpression)
        where TThen : DvlSqlEntityBase
    {
        var propInfo = PropertyHelpers.GetPropertyInfo(propertyExpression);

        return ThenIncludeProperty<TThen>(propInfo);
    }

    public DbSetCacheGroupThenIncludable<T1, TThen> ThenIncludeProperty<TThen>(PropertyInfo propInfo)
        where TThen : DvlSqlEntityBase
    {
        string includeKey = GenerateIncludeKey(propInfo.Name);
        var eWrapper = Includes.TryGetValue(includeKey, out var include) ? include.Entity : null;
        if (eWrapper == null)
        {
            eWrapper = DvlEntityWrapper<TThen>.Create(NameProvider).GetStruct();

            var lastInclude = Includes[LastIncludedKey!];
            AddAutomaticJoin(_includeEntityWrapper, eWrapper, lastInclude.FullSelectExpressionBuilder!,
                DvlSqlCache,
                lastInclude.NameProvider!,
                Options, JoinType.Left);
            AddThenInclude(propInfo, eWrapper, includeKey, lastInclude.FullSelectExpressionBuilder,
                lastInclude.NameProvider);
        }
        else LastIncludedKey = includeKey;

        return new DbSetCacheGroupThenIncludable<T1, TThen>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper,
            eWrapper, Includes,
            LastIncludedKey!,
            FullSelectExpressionBuilder,
            CurrentEntityWrapper);
    }

    public IThenIncludeGrouping<T1, TThen> ThenInclude<TThen>(
        Expression<Func<T2, IEnumerable<TThen>>> propertyExpression) where TThen : DvlSqlEntityBase
    {
        var propInfo = PropertyHelpers.GetPropertyInfo(propertyExpression);

        return ThenCollectionIncludeProperty<TThen>(propInfo);
    }

    public DbSetCacheGroupThenIncludable<T1, TThen> ThenCollectionIncludeProperty<TThen>(PropertyInfo propInfo)
        where TThen : DvlSqlEntityBase
    {
        string includeKey = GenerateIncludeKey(propInfo.Name);
        var eWrapper = Includes.TryGetValue(includeKey, out var include) ? include.Entity : null;
        if (eWrapper == null)
        {
            eWrapper = DvlEntityWrapper<TThen>.Create(NameProvider).GetStruct();
            AddThenCollectionInclude(propInfo, eWrapper, includeKey);
        }
        else LastIncludedKey = includeKey;

        return new DbSetCacheGroupThenIncludable<T1, TThen>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper,
            eWrapper, Includes,
            LastIncludedKey!,
            FullSelectExpressionBuilder,
            CurrentEntityWrapper);
    }

    private void AddThenInclude(PropertyInfo propertyInfo, DvlEntityWrapper entityWrapper, string includeKey,
        IFullSelectExpressionBuilder? fullSelectExpressionBuilder = null, INameProvider? nameProvider = null)
    {
        var lastInclude = Includes[LastIncludedKey!];
        var inc = new Include(propertyInfo, entityWrapper, false, lastInclude.Depth, fullSelectExpressionBuilder,
            DvlSqlCache,
            nameProvider,
            dtoMapper: DtoMapper);
        Includes.Add(includeKey, inc);
        lastInclude.AddNextInclude(inc);
        inc.PreviousInclude = lastInclude;
        LastIncludedKey = includeKey;
    }

    private void AddThenCollectionInclude(PropertyInfo propertyInfo, DvlEntityWrapper entityWrapper, string includeKey)
    {
        var lastInclude = Includes[LastIncludedKey!];
        var inc = new Include(propertyInfo, entityWrapper, true, lastInclude.Depth + 1,
            cache: DvlSqlCache,
            nameProvider: NameProvider.GetNew(),
            dtoMapper: DtoMapper);
        Includes.Add(includeKey, inc);
        lastInclude.AddNextInclude(inc);
        inc.PreviousInclude = lastInclude;
        LastIncludedKey = includeKey;
    }
}