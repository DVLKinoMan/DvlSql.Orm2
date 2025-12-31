using System.Linq.Expressions;
using System.Reflection;
using DvlSql.Orm.Extensions;

namespace DvlSql.Orm.Implementation;

internal partial class DbSetCache<TEntity>
{
    public override IThenIncludable<TEntity, TThen>
        Include<TThen>(Expression<Func<TEntity, TThen>> propertyExpression) => Include(propertyExpression, out _);

    public override IThenIncludable<TEntity, TThen> Include<TThen>(Expression<Func<TEntity, TThen>> propertyExpression,
        out DvlEntityWrapper<TThen>? genericEntityWrapper)
    {
        var propInfo = PropertyHelpers.GetPropertyInfo(propertyExpression);
        string includeKey = GenerateIncludeKey(propInfo.Name);
        var entityWrapper = Includes.TryGetValue(includeKey, out var include) ? include.Entity : null;
        genericEntityWrapper = null;
        if (entityWrapper == null)
        {
            genericEntityWrapper = DvlEntityWrapper<TThen>.Create(NameProvider);
            entityWrapper = genericEntityWrapper.GetStruct();
            AddAutomaticJoin(CurrentEntityWrapper, genericEntityWrapper, JoinType.Left);
            AddInclude(propInfo, entityWrapper);
        }
        else LastIncludedKey = includeKey;

        return new DbSetCacheThenIncludable<TEntity, TThen>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper,
            entityWrapper, Includes,
            LastIncludedKey!,
            FullSelectExpressionBuilder,
            CurrentEntityWrapper);
    }

    public override IThenIncludable<TEntity, TThen> Include<TThen>(
        Expression<Func<TEntity, IEnumerable<TThen>>> propertyExpression)
    {
        var propInfo = PropertyHelpers.GetPropertyInfo(propertyExpression);
        string includeKey = GenerateIncludeKey(propInfo.Name);
        var entityWrapper = Includes.TryGetValue(includeKey, out var include) ? include.Entity : null;
        if (entityWrapper == null)
        {
            var genericEntityWrapper = DvlEntityWrapper<TThen>.Create(NameProvider);
            entityWrapper = genericEntityWrapper.GetStruct();
            AddCollectionInclude(propInfo, entityWrapper);
        }
        else LastIncludedKey = includeKey;

        return new DbSetCacheThenIncludable<TEntity, TThen>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper,
            entityWrapper, Includes,
            LastIncludedKey!,
            FullSelectExpressionBuilder,
            CurrentEntityWrapper);
    }

    public override List<Include> GetRootIncludes() =>
        Includes.Values.Where(v => v is { IsRoot: true, Depth: 0 or 1 }).ToList();

    private void AddInclude(PropertyInfo propertyInfo, DvlEntityWrapper entityWrapper)
    {
        Includes.TryAdd(propertyInfo.Name, new Include(propertyInfo, entityWrapper));
        LastIncludedKey = propertyInfo.Name;
    }

    private void AddCollectionInclude(PropertyInfo propertyInfo, DvlEntityWrapper entityWrapper)
    {
        Includes.TryAdd(propertyInfo.Name,
            new Include(propertyInfo, entityWrapper, true, 1,
                cache: DvlSqlCache,
                nameProvider: NameProvider.GetNew(),
                dtoMapper: DtoMapper));
        LastIncludedKey = propertyInfo.Name;
    }

    private void ClearIncludes()
    {
        Includes.Clear();
        LastIncludedKey = null;
    }

    protected string GenerateIncludeKey(string propertyName) =>
        $"{(LastIncludedKey == null ? string.Empty : $"{LastIncludedKey}/")}{propertyName}";
}

internal class DbSetCacheThenIncludable<T1, T2>(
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
        IThenIncludable<T1, T2>
    where T1 : DvlSqlEntityBase
    where T2 : DvlSqlEntityBase
{
    private readonly DvlEntityWrapper _includeEntityWrapper = typeof(T2) != includeEntityWrapper.Type
        ? throw new InvalidOperationException($"Included entity types do not match to {typeof(T2).Name}")
        : includeEntityWrapper;

    public IThenIncludable<T1, TThen> ThenInclude<TThen>(Expression<Func<T2, TThen>> propertyExpression)
        where TThen : DvlSqlEntityBase =>
        ThenInclude(propertyExpression, out _);

    public IThenIncludable<T1, TThen> ThenInclude<TThen>(Expression<Func<T2, TThen?>> propertyExpression,
        out DvlEntityWrapper<TThen>? genericEntityWrapper) where TThen : DvlSqlEntityBase
    {
        var propInfo = PropertyHelpers.GetPropertyInfo(propertyExpression);
        string includeKey = GenerateIncludeKey(propInfo.Name);
        var entityWrapper = Includes.TryGetValue(includeKey, out var include) ? include.Entity : null;
        genericEntityWrapper = null;
        if (entityWrapper == null)
        {
            genericEntityWrapper = DvlEntityWrapper<TThen>.Create(NameProvider);
            entityWrapper = genericEntityWrapper.GetStruct();

            //If this include is not happening after collection was involved in include chain
            if (Includes[LastIncludedKey!].Depth == 0)
            {
                AddAutomaticJoin(_includeEntityWrapper, entityWrapper, FullSelectExpressionBuilder, DvlSqlCache,
                    NameProvider,
                    Options, JoinType.Left);
                AddThenInclude(propInfo, entityWrapper, includeKey);
            }
            else
            {
                genericEntityWrapper = null;
                var lastInclude = Includes[LastIncludedKey!];
                AddAutomaticJoin(_includeEntityWrapper, entityWrapper, lastInclude.FullSelectExpressionBuilder!,
                    DvlSqlCache,
                    lastInclude.NameProvider!,
                    Options, JoinType.Left);
                AddThenInclude(propInfo, entityWrapper, includeKey, lastInclude.FullSelectExpressionBuilder,
                    lastInclude.NameProvider);
            }
        }
        else LastIncludedKey = includeKey;

        return new DbSetCacheThenIncludable<T1, TThen>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper,
            entityWrapper, Includes,
            LastIncludedKey!,
            FullSelectExpressionBuilder,
            CurrentEntityWrapper);
    }

    public IThenIncludable<T1, TThen> ThenInclude<TThen>(Expression<Func<T2, IEnumerable<TThen>>> propertyExpression)
        where TThen : DvlSqlEntityBase
    {
        var propInfo = PropertyHelpers.GetPropertyInfo(propertyExpression);
        string includeKey = GenerateIncludeKey(propInfo.Name);
        var entityWrapper = Includes.TryGetValue(includeKey, out var include) ? include.Entity : null;
        if (entityWrapper == null)
        {
            entityWrapper = DvlEntityWrapper<TThen>.Create(NameProvider).GetStruct();
            AddThenCollectionInclude(propInfo, entityWrapper, includeKey);
        }
        else LastIncludedKey = includeKey;

        return new DbSetCacheThenIncludable<T1, TThen>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper,
            entityWrapper, Includes,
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
            DtoMapper);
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