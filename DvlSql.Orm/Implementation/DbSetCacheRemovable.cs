using System.Collections;
using System.Linq.Expressions;
using DvlSql.Expressions;
using DvlSql.Orm.Extensions;

namespace DvlSql.Orm.Implementation;

internal class DbSetCacheRemovable<T> : IIncludeExecutable<T>, IRemovable<T>
    where T : DvlSqlEntityBase
{
    protected readonly IDvlSql DvlSql;
    protected readonly IDvlSqlCache DvlSqlCache;
    protected readonly INameProvider NameProvider;
    protected readonly IDtoMapper DtoMapper;
    protected readonly DvlSqlDbContextOptions Options;
    protected readonly IDeleteExpressionBuilder<T> DeleteExpressionBuilder;

    private readonly IIncludable<T>? _includable;

    public DbSetCacheRemovable(IDvlSql sql, IDvlSqlCache dvlSqlCache, INameProvider nameProvider,
        IDtoMapper dtoMapper,
        DvlSqlDbContextOptions options,
        IIncludable<T>? includable,
        DvlEntityWrapper<T>? dvlEntityWrapper = null,
        IDeleteExpressionBuilder<T>? deleteExpressionBuilder = null)
    {
        DvlSql = sql;
        DvlSqlCache = dvlSqlCache;
        NameProvider = nameProvider;
        DtoMapper = dtoMapper;
        Options = options;
        DeleteExpressionBuilder = deleteExpressionBuilder ??
                                  IDeleteExpressionBuilder<T>.CreateDefault(sql, dvlSqlCache, nameProvider, dtoMapper,
                                      options,
                                      dvlEntityWrapper);
        _includable = includable;
    }

    public IIncludeExecutable<T> Remove(T value)
    {
        DeleteExpressionBuilder.VisitDelete(value);
        return this;
    }

    public IIncludeExecutable<T> RemoveRange(IEnumerable<T> values)
    {
        DeleteExpressionBuilder.VisitDeleteRange(values);
        return this;
    }

    public IIncludeExecutable<T> Remove(DvlSqlBinaryExpression binaryExpression)
    {
        DeleteExpressionBuilder.VisitWhere(binaryExpression);
        return this;
    }

    public IIncludeExecutable<T> Remove<TDto>(TDto value) where TDto : DvlCommandDtoBase<T>
    {
        DeleteExpressionBuilder.VisitDelete(value);
        return this;
    }

    public IIncludeExecutable<T> RemoveRange<TDto>(IEnumerable<TDto> values) where TDto : DvlCommandDtoBase<T>
    {
        DeleteExpressionBuilder.VisitDeleteRange(values);
        return this;
    }

    public async Task<List<object>> ExecuteAsync(IDvlSqlConnection? dvlSqlConnection = null, int? timeout = null,
        CancellationToken cancellationToken = default)
    {
        var includes = _includable?.GetRootIncludes();
        if (includes != null && includes.Count != 0)
        {
            var valuesFromDb = await _includable!
                                   .Where(DeleteExpressionBuilder.WhereExpression)
                                   .ToListAsync(timeout, token: cancellationToken)
                               ?? throw new InvalidOperationException("Values have not been found");

            DeleteExpressionBuilder.SetValues(valuesFromDb!);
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
                         EnumerableHelpers.ConvertToObjectList(DeleteExpressionBuilder.Values),
                         TypeHelpers.GetRealType(typeof(T)),
                         includes))
                result.AddRange(await executable.ExecuteAsync(connection, timeout, cancellationToken));
        }

        if (needToCommit)
            await connection.CommitAsync(cancellationToken);

        return result;
    }

    // private IEnumerable<IAddRemoveExecutable> GetExecutable(object obj, Type type, List<Include>? includes = null,
    //     Action<object>? afterAction = null)
    // {
    //     // var dictIncludes = includes?.ToDictionary(i => i.PropertyInfo) ?? [];
    //
    //     var (collectionIncludes, notCollectionIncludes) =
    //         includes?.PartitionByPredicate(inc => inc.IsCollection) ?? ([], []);
    //
    //     foreach (var item in collectionIncludes.SelectMany(include => GetExecutableCollection(
    //                  (include.PropertyInfo.GetValue(obj) as IEnumerable<object>)!.ConvertToObjectList(),
    //                  PropertyHelpers.GetRealType(include.PropertyInfo),
    //                  include.NextIncludes)))
    //         yield return item;
    //
    //     // Actual remove happening here
    //     var cacheRemovable = Activator.CreateInstance(
    //         typeof(DbSetCacheRemovable<>).MakeGenericType(type),
    //         [
    //             DvlSql, NameProvider, Options, null, null, null
    //         ]);
    //     var instance = Activator.CreateInstance(typeof(RemoveRangeExecutor<>).MakeGenericType(type),
    //         [EnumerableHelpers.ConvertToConcreteList((IEnumerable)obj, type), cacheRemovable, afterAction]);
    //
    //     yield return (instance as IAddRemoveExecutable)!;
    //
    //     foreach (var item in notCollectionIncludes.SelectMany(include => GetExecutable(
    //                  include.PropertyInfo.GetValue(obj),
    //                  PropertyHelpers.GetRealType(include.PropertyInfo), include.NextIncludes)))
    //         yield return item;
    // }

    private IEnumerable<IAddRemoveExecutable> GetExecutableCollection(List<object> objects, Type type,
        List<Include>? includes = null,
        Action<List<object>>? afterAction = null)
    {
        // var dictIncludes = includes?.ToDictionary(i => i.PropertyInfo) ?? [];

        var (collectionIncludes, notCollectionIncludes) =
            includes?.PartitionByPredicate(inc => inc.IsCollection) ?? default;

        foreach (var (include, objs) in collectionIncludes.Select(inc =>
                 {
                     var primaryKeyProp =
                         EntityRelationshipHelper.GetPrimaryKeyProperty(
                             PropertyHelpers.GetRealType(inc.PropertyInfo), Options.PrimaryKeyPattern);

                     var needToDeleteObjects = objects
                         .SelectMany(obj =>
                             inc.PropertyInfo.GetValue(obj) is IEnumerable enumerable
                                 ? EnumerableHelpers.ConvertToConcrete(enumerable,
                                     en => (Value: (object?)en, PrimaryKey: primaryKeyProp.GetValue(en)))
                                 : [(null, null)])
                         .Where(sel => sel.Value is not null)
                         .DistinctBy(sel => sel.PrimaryKey)
                         .Select(sel => sel.Value)
                         .ToList();

                     return (inc, needToDeleteObjects);
                 }))
            if (objs.Count != 0 && include.PropertyInfo.GetAttribute<RemoveCascadeAttribute>() is not null)
                foreach (var item in GetExecutableCollection(objs, PropertyHelpers.GetRealType(include.PropertyInfo),
                             include.NextIncludes))
                    yield return item;

        // Actual delete happening here
        var cacheRemovable = Activator.CreateInstance(
            typeof(DbSetCacheRemovable<>).MakeGenericType(type),
            [
                DvlSql, DvlSqlCache, NameProvider, DtoMapper, Options, null, null, null
            ]);
        var instance = Activator.CreateInstance(typeof(RemoveRangeExecutor<>).MakeGenericType(type),
            [EnumerableHelpers.ConvertToConcreteList(objects, type), cacheRemovable, afterAction]);

        yield return (instance as IAddRemoveExecutable)!;

        foreach (var (include, objs) in notCollectionIncludes.Select(inc =>
                 {
                     var primaryKeyProp =
                         EntityRelationshipHelper.GetPrimaryKeyProperty(
                             PropertyHelpers.GetRealType(inc.PropertyInfo), Options.PrimaryKeyPattern);

                     var needToDeleteObjects = objects
                         .Select<object, (object? Value, object? PrimaryKey)>(obj =>
                             inc.PropertyInfo.GetValue(obj) is { } notNullValue
                                 ? (Value: notNullValue, PrimaryKey: primaryKeyProp.GetValue(notNullValue))
                                 : (default, default))
                         .Where(sel => sel.Value is not null)
                         .DistinctBy(sel => sel.PrimaryKey)
                         .Select(sel => sel.Value)
                         .ToList();

                     return (inc, needToDeleteObjects);
                 }))
            if (objs.Count != 0 && include.PropertyInfo.GetAttribute<RemoveCascadeAttribute>() is not null)
                foreach (var item in GetExecutableCollection(objs, PropertyHelpers.GetRealType(include.PropertyInfo),
                             include.NextIncludes))
                    yield return item;
    }

    public IThenIncludeExecutable<T, TThen> Include<TThen>(Expression<Func<T, TThen>> propertyExpression)
        where TThen : DvlSqlEntityBase
    {
        var include = _includable!.Include(propertyExpression);
        return new DbSetCacheRemovableThenIncludable<T, TThen>(DvlSql, DvlSqlCache, NameProvider, DtoMapper, Options,
            include,
            DeleteExpressionBuilder);
    }

    public IThenIncludeExecutable<T, TThen> Include<TThen>(Expression<Func<T, IEnumerable<TThen>>> propertyExpression)
        where TThen : DvlSqlEntityBase
    {
        var include = _includable!.Include(propertyExpression);
        return new DbSetCacheRemovableThenIncludable<T, TThen>(DvlSql, DvlSqlCache, NameProvider, DtoMapper, Options,
            include,
            DeleteExpressionBuilder);
    }
}

internal class DbSetCacheRemovableThenIncludable<T1, T2>(
    IDvlSql sql,
    IDvlSqlCache dvlSqlCache,
    INameProvider nameProvider,
    IDtoMapper dtoMapper,
    DvlSqlDbContextOptions options,
    IThenIncludable<T1, T2> thenIncludable,
    IDeleteExpressionBuilder<T1> deleteExpressionBuilder)
    : DbSetCacheRemovable<T1>(sql, dvlSqlCache, nameProvider, dtoMapper, options, thenIncludable, null,
            deleteExpressionBuilder),
        IThenIncludeExecutable<T1, T2>
    where T1 : DvlSqlEntityBase
    where T2 : DvlSqlEntityBase
{
    public IThenIncludeExecutable<T1, TThen> ThenInclude<TThen>(Expression<Func<T2, TThen>> propertyExpression)
        where TThen : DvlSqlEntityBase
    {
        var thenInclude = thenIncludable.ThenInclude(propertyExpression);
        return new DbSetCacheRemovableThenIncludable<T1, TThen>(DvlSql, DvlSqlCache, NameProvider, DtoMapper, Options,
            thenInclude,
            DeleteExpressionBuilder);
    }

    public IThenIncludeExecutable<T1, TThen> ThenInclude<TThen>(
        Expression<Func<T2, IEnumerable<TThen>>> propertyExpression)
        where TThen : DvlSqlEntityBase
    {
        var thenInclude = thenIncludable.ThenInclude(propertyExpression);
        return new DbSetCacheRemovableThenIncludable<T1, TThen>(DvlSql, DvlSqlCache, NameProvider, DtoMapper, Options,
            thenInclude,
            DeleteExpressionBuilder);
    }
}