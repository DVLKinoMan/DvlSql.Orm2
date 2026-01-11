using System.Collections;
using System.Linq.Expressions;
using System.Reflection;
using DvlSql.Expressions;
using DvlSql.Orm.Extensions;

namespace DvlSql.Orm.Implementation;

internal class DbSetCacheRemovable<TEntity> : IIncludeExecutable<TEntity>, IRemovable<TEntity>
    where TEntity : DvlSqlEntityBase
{
    protected readonly IDvlSql DvlSql;
    protected readonly IDvlSqlCache DvlSqlCache;
    protected readonly INameProvider NameProvider;
    protected readonly IDtoMapper DtoMapper;
    protected readonly DvlSqlDbContextOptions Options;
    protected readonly IDeleteExpressionBuilder<TEntity> DeleteExpressionBuilder;

    private readonly IIncludable<TEntity>? _includable;
    private readonly DvlEntityWrapper<TEntity>? _dvlEntityWrapper;

    public DbSetCacheRemovable(IDvlSql sql, IDvlSqlCache dvlSqlCache, INameProvider nameProvider,
        IDtoMapper dtoMapper,
        DvlSqlDbContextOptions options,
        IIncludable<TEntity>? includable,
        DvlEntityWrapper<TEntity>? dvlEntityWrapper = null,
        IDeleteExpressionBuilder<TEntity>? deleteExpressionBuilder = null)
    {
        DvlSql = sql;
        DvlSqlCache = dvlSqlCache;
        NameProvider = nameProvider;
        DtoMapper = dtoMapper;
        Options = options;
        DeleteExpressionBuilder = deleteExpressionBuilder ??
                                  IDeleteExpressionBuilder<TEntity>.CreateDefault(sql, dvlSqlCache, nameProvider, dtoMapper,
                                      options,
                                      dvlEntityWrapper);
        _includable = includable;
        _dvlEntityWrapper = dvlEntityWrapper;
    }

    public IIncludeExecutable<TEntity> Remove(TEntity value)
    {
        DeleteExpressionBuilder.VisitDelete(value);
        return this;
    }

    public IIncludeExecutable<TEntity> RemoveRange(IEnumerable<TEntity> values)
    {
        DeleteExpressionBuilder.VisitDeleteRange(values);
        return this;
    }

    public IIncludeExecutable<TEntity> Remove(DvlSqlBinaryExpression binaryExpression)
    {
        DeleteExpressionBuilder.VisitWhere(binaryExpression);
        return this;
    }

    public IIncludeExecutable<TEntity> Remove<TDto>(TDto value) where TDto : DvlCommandDtoBase<TEntity>
    {
        DeleteExpressionBuilder.VisitDelete(value);
        return this;
    }

    public IIncludeExecutable<TEntity> RemoveRange<TDto>(IEnumerable<TDto> values) where TDto : DvlCommandDtoBase<TEntity>
    {
        DeleteExpressionBuilder.VisitDeleteRange(values);
        return this;
    }

    public IAddRemoveExecutable RemoveWithIncludes<TDto>(TDto value) where TDto : DvlCommandDtoBaseIncludable<TEntity>
    {
        DeleteExpressionBuilder.VisitDelete(value);
        
        var dtoType = typeof(TDto);

        var implementsInterface = 
            typeof(ICommandIncludable<TEntity>).IsAssignableFrom(dtoType);

        if (implementsInterface)
        {
            var prop = dtoType.GetProperty(
                nameof(ICommandIncludable<DvlSqlEntityBase>.CommandIncludesFunc),
                BindingFlags.Public | BindingFlags.Static);

            if (prop is null || prop.PropertyType != typeof(Func<IIncludeExecutable<TEntity>, IIncludeExecutable<TEntity>>))
                throw new InvalidOperationException(
                    $"Dto {dtoType.Name} must define public static Func {nameof(ICommandIncludable<DvlSqlEntityBase>.CommandIncludesFunc)} {{ get; }}");

            var includeFunc = (Func<IIncludeExecutable<TEntity>, IIncludeExecutable<TEntity>>)prop.GetValue(null)!;

            return includeFunc(this);
        }

        throw new InvalidOperationException(
            $"Dto {dtoType.Name} does not implement {typeof(ICommandIncludable<>)}");
    }

    public IAddRemoveExecutable RemoveRangeWithIncludes<TDto>(IEnumerable<TDto> values) where TDto : DvlCommandDtoBaseIncludable<TEntity>
    {
        DeleteExpressionBuilder.VisitDeleteRange(values);
        
        var dtoType = typeof(TDto);

        var implementsInterface = 
            typeof(ICommandIncludable<TEntity>).IsAssignableFrom(dtoType);

        if (implementsInterface)
        {
            var prop = dtoType.GetProperty(
                nameof(ICommandIncludable<DvlSqlEntityBase>.CommandIncludesFunc),
                BindingFlags.Public | BindingFlags.Static);

            if (prop is null || prop.PropertyType != typeof(Func<IIncludeExecutable<TEntity>, IIncludeExecutable<TEntity>>))
                throw new InvalidOperationException(
                    $"Dto {dtoType.Name} must define public static Func {nameof(ICommandIncludable<DvlSqlEntityBase>.CommandIncludesFunc)} {{ get; }}");

            var includeFunc = (Func<IIncludeExecutable<TEntity>, IIncludeExecutable<TEntity>>)prop.GetValue(null)!;

            return includeFunc(this);
        }

        throw new InvalidOperationException(
            $"Dto {dtoType.Name} does not implement {typeof(ICommandIncludable<>)}");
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
                         TypeHelpers.GetRealType(typeof(TEntity)),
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
                DvlSql, DvlSqlCache, NameProvider, DtoMapper, Options, null, _dvlEntityWrapper, null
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

    public IThenIncludeExecutable<TEntity, TThen> Include<TThen>(Expression<Func<TEntity, TThen>> propertyExpression)
        where TThen : DvlSqlEntityBase
    {
        var include = _includable!.Include(propertyExpression);
        return new DbSetCacheRemovableThenIncludable<TEntity, TThen>(DvlSql, DvlSqlCache, NameProvider, DtoMapper, Options,
            include,
            DeleteExpressionBuilder);
    }

    public IThenIncludeExecutable<TEntity, TThen> Include<TThen>(Expression<Func<TEntity, IEnumerable<TThen>>> propertyExpression)
        where TThen : DvlSqlEntityBase
    {
        var include = _includable!.Include(propertyExpression);
        return new DbSetCacheRemovableThenIncludable<TEntity, TThen>(DvlSql, DvlSqlCache, NameProvider, DtoMapper, Options,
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