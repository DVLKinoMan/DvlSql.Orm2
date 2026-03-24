using System.Collections;
using System.Linq.Expressions;
using DvlSql.Orm.Extensions;

namespace DvlSql.Orm.Implementation;

internal class DbSetCacheDtoRemovable<TDto, T>(
    IDvlSql sql,
    IDvlSqlCache dvlSqlCache,
    INameProvider nameProvider,
    IDtoMapper dtoMapper,
    DvlSqlDbContextOptions options,
    IIncludable<T>? includable,
    DvlEntityWrapper<T>? dvlEntityWrapper = null,
    IDeleteExpressionBuilder<T>? deleteExpressionBuilder = null)
    : IIncludeExecutable<T>
    where TDto : DvlCommandDtoBase<T>
    where T : DvlSqlEntityBase
{
    protected readonly IDvlSql DvlSql = sql;
    protected readonly IDvlSqlCache DvlSqlCache = dvlSqlCache;
    protected readonly INameProvider NameProvider = nameProvider;
    protected readonly IDtoMapper DtoMapper = dtoMapper;
    protected readonly DvlSqlDbContextOptions Options = options;
    protected readonly IDeleteExpressionBuilder<T> DeleteExpressionBuilder = deleteExpressionBuilder ??
                                                                             IDeleteExpressionBuilder<T>.CreateDefault(sql, dvlSqlCache, nameProvider, dtoMapper,
                                                                                 options,
                                                                                 dvlEntityWrapper);

    public async Task<List<object>> ExecuteAsync(IDvlSqlConnection? dvlSqlConnection = null, int? timeout = null,
        CancellationToken cancellationToken = default)
    {
        var includes = includable?.GetRootIncludes();
        if (includes != null && includes.Count != 0)
        {
            var valuesFromDb = await includable!
                                   .Where(DeleteExpressionBuilder.WhereExpression)
                                   .ToListAsync<TDto>(timeout, token: cancellationToken)
                               ?? throw new InvalidOperationException("Values have not been found");

            DeleteExpressionBuilder.SetDtoValues(System.Exts.Extensions.ConvertToObjectList(valuesFromDb));
        }

        var (connection, needToCommit) = dvlSqlConnection is null
            ? (await DvlSql.BeginTransactionAsync(cancellationToken), true)
            : (dvlSqlConnection, false);

        List<object> result;
        if (includes == null || includes.Count == 0)
        {
            result = await DeleteExpressionBuilder.ExecuteAsync(connection, timeout, cancellationToken);
        }
        else
        {
            result = [];
            foreach (var executable in GetExecutableCollection(
                         DeleteExpressionBuilder.DtoValues,
                         TypeHelpers.GetRealType(typeof(TDto)),
                         TypeHelpers.GetRealType(typeof(T)),
                         includes))
                result.AddRange(await executable.ExecuteAsync(connection, timeout, cancellationToken));
        }

        if (needToCommit)
            await connection.CommitAsync(cancellationToken);

        return result;
    }

    private IEnumerable<IAddRemoveExecutable> GetExecutableCollection(List<object> objects, Type dtoType,
        Type entityType,
        List<Include>? includes = null,
        Action<List<object>>? afterAction = null)
    {
        // var dictIncludes = includes?.ToDictionary(i => i.PropertyInfo) ?? [];

        var (collectionIncludes, notCollectionIncludes) =
            includes?.PartitionByPredicate(inc => inc.IsCollection) ?? default;

        foreach (var (include, dtoProp, objs) in collectionIncludes.Select(inc =>
                 {
                     var primaryKeyProp =
                         EntityRelationshipHelper.GetPrimaryKeyProperty(
                             PropertyHelpers.GetRealType(inc.PropertyInfo), Options.PrimaryKeyPattern);
                     var prop = inc.PropertyInfo;
                     var dtoProp = DvlSqlCache.GetDtoProperty(dtoType, prop);
                     var dtoPrimaryKeyProp =
                         DvlSqlCache.GetDtoProperty(PropertyHelpers.GetRealType(dtoProp), primaryKeyProp);

                     var needToDeleteObjects = objects
                         .SelectMany(obj =>
                             dtoProp.GetValue(obj) is IEnumerable enumerable
                                 ? System.Exts.Extensions.ConvertToConcrete(enumerable,
                                     en => (Value: (object?)en, PrimaryKey: dtoPrimaryKeyProp.GetValue(en)))
                                 : [(null, null)])
                         .Where(sel => sel.Value is not null)
                         .DistinctBy(sel => sel.PrimaryKey)
                         .Select(sel => sel.Value)
                         .ToList();

                     return (inc, dtoProp, needToDeleteObjects);
                 }))
            if (objs.Count != 0 && include.PropertyInfo.GetAttribute<RemoveCascadeAttribute>() is not null)
                foreach (var item in GetExecutableCollection(objs,
                             PropertyHelpers.GetRealType(dtoProp),
                             PropertyHelpers.GetRealType(include.PropertyInfo),
                             include.NextIncludes))
                    yield return item;

        // Actual delete happening here
        var cacheRemovable = Activator.CreateInstance(
            typeof(DbSetCacheRemovable<>).MakeGenericType(entityType),
            [
                DvlSql, DvlSqlCache, NameProvider, DtoMapper, Options, null, null, null
            ]);
        var instance = Activator.CreateInstance(typeof(RemoveDtoRangeExecutor<,>).MakeGenericType(dtoType, entityType),
            [System.Exts.Extensions.ConvertToConcreteList(objects, dtoType), cacheRemovable, afterAction]);

        yield return (instance as IAddRemoveExecutable)!;

        foreach (var (include, dtoProp, objs) in notCollectionIncludes.Select(inc =>
                 {
                     var primaryKeyProp =
                         EntityRelationshipHelper.GetPrimaryKeyProperty(
                             PropertyHelpers.GetRealType(inc.PropertyInfo), Options.PrimaryKeyPattern);
                     var prop = inc.PropertyInfo;
                     var dtoProp = DvlSqlCache.GetDtoProperty(dtoType, prop);
                     var dtoPrimaryKeyProp =
                         DvlSqlCache.GetDtoProperty(PropertyHelpers.GetRealType(dtoProp), primaryKeyProp);

                     var needToDeleteObjects = objects
                         .Select<object, (object? Value, object? PrimaryKey)>(obj =>
                             dtoProp.GetValue(obj) is { } notNullValue
                                 ? (Value: notNullValue, PrimaryKey: dtoPrimaryKeyProp.GetValue(notNullValue))
                                 : (default, default))
                         .Where(sel => sel.Value is not null)
                         .DistinctBy(sel => sel.PrimaryKey)
                         .Select(sel => sel.Value)
                         .ToList();

                     return (inc, dtoProp, needToDeleteObjects);
                 }))
            if (objs.Count != 0 && include.PropertyInfo.GetAttribute<RemoveCascadeAttribute>() is not null)
                foreach (var item in GetExecutableCollection(objs,
                             PropertyHelpers.GetRealType(dtoProp),
                             PropertyHelpers.GetRealType(include.PropertyInfo),
                             include.NextIncludes))
                    yield return item;
    }

    public IThenIncludeExecutable<T, TThen> Include<TThen>(Expression<Func<T, TThen>> propertyExpression)
        where TThen : DvlSqlEntityBase
    {
        var include = includable!.Include(propertyExpression);
        return new DbSetCacheDtoRemovableThenIncludable<TDto, T, TThen>(DvlSql, DvlSqlCache, NameProvider, DtoMapper, Options,
            include,
            DeleteExpressionBuilder);
    }

    public IThenIncludeExecutable<T, TThen> Include<TThen>(Expression<Func<T, IEnumerable<TThen>>> propertyExpression)
        where TThen : DvlSqlEntityBase
    {
        var include = includable!.Include(propertyExpression);
        return new DbSetCacheDtoRemovableThenIncludable<TDto, T, TThen>(DvlSql, DvlSqlCache, NameProvider, DtoMapper, Options,
            include,
            DeleteExpressionBuilder);
    }
}

internal class DbSetCacheDtoRemovableThenIncludable<TDto, T1, T2>(
    IDvlSql sql,
    IDvlSqlCache dvlSqlCache,
    INameProvider nameProvider,
    IDtoMapper dtoMapper,
    DvlSqlDbContextOptions options,
    IThenIncludable<T1, T2> thenIncludable,
    IDeleteExpressionBuilder<T1> deleteExpressionBuilder)
    : DbSetCacheDtoRemovable<TDto, T1>(sql, dvlSqlCache, nameProvider, dtoMapper, options, thenIncludable, null,
            deleteExpressionBuilder),
        IThenIncludeExecutable<T1, T2>
    where TDto : DvlCommandDtoBase<T1>
    where T1 : DvlSqlEntityBase
    where T2 : DvlSqlEntityBase
{
    public IThenIncludeExecutable<T1, TThen> ThenInclude<TThen>(Expression<Func<T2, TThen>> propertyExpression)
        where TThen : DvlSqlEntityBase
    {
        var thenInclude = thenIncludable.ThenInclude(propertyExpression);
        return new DbSetCacheDtoRemovableThenIncludable<TDto, T1, TThen>(DvlSql, DvlSqlCache, NameProvider, DtoMapper, Options,
            thenInclude,
            DeleteExpressionBuilder);
    }

    public IThenIncludeExecutable<T1, TThen> ThenInclude<TThen>(
        Expression<Func<T2, IEnumerable<TThen>>> propertyExpression)
        where TThen : DvlSqlEntityBase
    {
        var thenInclude = thenIncludable.ThenInclude(propertyExpression);
        return new DbSetCacheDtoRemovableThenIncludable<TDto, T1, TThen>(DvlSql, DvlSqlCache, NameProvider, DtoMapper, Options,
            thenInclude,
            DeleteExpressionBuilder);
    }
}