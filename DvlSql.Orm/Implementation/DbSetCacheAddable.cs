using System.Collections;
using System.Linq.Expressions;
using System.Reflection;
using DvlSql.Orm.Extensions;

namespace DvlSql.Orm.Implementation;

internal class DbSetCacheAddable<TEntity> : IAddable<TEntity>, IIncludeExecutable<TEntity>
    where TEntity : DvlSqlEntityBase
{
    protected readonly IDvlSql DvlSql;
    protected readonly IDvlSqlCache DvlSqlCache;
    protected readonly INameProvider NameProvider;
    protected readonly DvlSqlDbContextOptions Options;
    protected readonly IDtoMapper DtoMapper;
    protected readonly IInsertExpressionBuilder<TEntity> InsertExpressionBuilder;

    protected readonly Dictionary<string, Include> Includes;

    protected string? LastIncludedKey { get; set; }

    public DbSetCacheAddable(IDvlSql sql, IDvlSqlCache cache, INameProvider nameProvider,
        DvlSqlDbContextOptions options,
        IDtoMapper dtoMapper,
        Dictionary<string, Include>? includes = null,
        IInsertExpressionBuilder<TEntity>? insertExpressionBuilder = null,
        string? lastIncludedKey = null)
    {
        DvlSql = sql;
        DvlSqlCache = cache;
        NameProvider = nameProvider;
        Options = options;
        DtoMapper = dtoMapper;
        InsertExpressionBuilder = insertExpressionBuilder ??
                                  IInsertExpressionBuilder<TEntity>.CreateDefault(sql, DvlSqlCache, nameProvider,
                                      dtoMapper, options);
        Includes = includes ?? [];
        LastIncludedKey = lastIncludedKey;
    }

    public DbSetCacheAddable(IDvlSql sql, IDvlSqlCache cache, INameProvider nameProvider,
        DvlSqlDbContextOptions options,
        IDtoMapper dtoMapper,
        List<Include> includes,
        IInsertExpressionBuilder<TEntity>? insertExpressionBuilder = null,
        string? lastIncludedKey = null) : this(sql, cache, nameProvider, options, dtoMapper,
        (Dictionary<string, Include>?)null,
        insertExpressionBuilder, lastIncludedKey)
    {
        Includes = includes.ToDictionary(inc =>
            GenerateIncludeKey(inc.PropertyInfo.Name)); // Inside includes will not be in this dictionary keys
    }

    public IIncludeExecutable<TEntity> Add(TEntity value)
    {
        InsertExpressionBuilder.VisitAdd(value);
        return this;
    }

    public IIncludeExecutable<TEntity> AddRange(IEnumerable<TEntity> values)
    {
        InsertExpressionBuilder.VisitAddRange(values);
        return this;
    }

    public IIncludeExecutable<TEntity> Add<TDto>(TDto value) where TDto : DvlCommandDtoBase<TEntity>
    {
        InsertExpressionBuilder.VisitAdd(value);
        return new DbSetCacheDtoAddable<TDto, TEntity>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper, Includes,
            InsertExpressionBuilder);
    }

    public IIncludeExecutable<TEntity> AddRange<TDto>(IEnumerable<TDto> values) where TDto : DvlCommandDtoBase<TEntity>
    {
        InsertExpressionBuilder.VisitAddRange(values);
        return new DbSetCacheDtoAddable<TDto, TEntity>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper, Includes,
            InsertExpressionBuilder);
    }

    public IAddRemoveExecutable AddWithIncludes<TDto>(TDto value) where TDto : DvlCommandDtoBaseIncludable<TEntity>
    {
        InsertExpressionBuilder.VisitAdd(value);
        var addable = new DbSetCacheDtoAddable<TDto, TEntity>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper, Includes,
            InsertExpressionBuilder);
        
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

            return includeFunc(addable);
        }

        throw new InvalidOperationException(
            $"Dto {dtoType.Name} does not implement {typeof(ICommandIncludable<>)}");
    }

    public IAddRemoveExecutable AddRangeWithIncludes<TDto>(IEnumerable<TDto> values) where TDto : DvlCommandDtoBaseIncludable<TEntity>
    { 
        InsertExpressionBuilder.VisitAddRange(values);
        var addable = new DbSetCacheDtoAddable<TDto, TEntity>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper, Includes,
            InsertExpressionBuilder);
        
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

            return includeFunc(addable);
        }

        throw new InvalidOperationException(
            $"Dto {dtoType.Name} does not implement {typeof(ICommandIncludable<>)}");
    }

    public async Task<List<object>> ExecuteAsync(IDvlSqlConnection? dvlSqlConnection = null, int? timeout = default,
        CancellationToken cancellationToken = default)
    {
        var (connection, needToCommit) = dvlSqlConnection is null
            ? (await DvlSql.BeginTransactionAsync(cancellationToken), true)
            : (dvlSqlConnection, false);

        List<object> result;

        if (Includes.Count == 0)
        {
            result = await InsertExpressionBuilder.ExecuteAsync(connection, timeout, cancellationToken);
        }
        else
        {
            result = [];
            foreach (var executable in GetExecutableCollection(
                         System.Exts.Extensions.ConvertToObjectList(InsertExpressionBuilder.Values),
                         TypeHelpers.GetRealType(typeof(TEntity)),
                         Includes.Values.Where(
                             inc => inc is { IsRoot: true, PreviousInclude: null }).ToList(),
                             primaryKeyValues =>
                             {
                                 var primaryKeyProp =
                                     EntityRelationshipHelper.GetPrimaryKeyProperty<TEntity>(Options.PrimaryKeyPattern) ??
                                     throw new NotSupportedException(
                                         "The Primary Key Property was not found");

                                 for (int i = 0; i < primaryKeyValues.Count; i++)
                                     primaryKeyProp.SetValue(InsertExpressionBuilder.Values[i], primaryKeyValues[i]);
                             }))
            result.AddRange(await executable.ExecuteAsync(connection, timeout, cancellationToken));
        }

        if (needToCommit)
            await connection.CommitAsync(cancellationToken);

        return result;
    }

    private IEnumerable<IAddRemoveExecutable> GetExecutableCollection(List<object> objects, Type type,
        List<Include>? includes = null,
        Action<List<object>>? afterAction = null)
    {
        // var dictIncludes = includes?.ToDictionary(i => i.PropertyInfo) ?? [];
        var typePrimaryKeyProp = EntityRelationshipHelper.GetPrimaryKeyProperty(type, Options.PrimaryKeyPattern);

        var (collectionIncludes, notCollectionIncludes) =
            includes?.PartitionByPredicate(inc => inc.IsCollection) ?? default;

        foreach (var (include, objsNeededToAdd) in notCollectionIncludes.Select(inc =>
                 {
                     var primaryKeyProp =
                         EntityRelationshipHelper.GetPrimaryKeyProperty(
                             PropertyHelpers.GetRealType(inc.PropertyInfo), Options.PrimaryKeyPattern);

                     var needToAddObjects = objects
                         .Select(obj =>
                             inc.PropertyInfo.GetValue(obj) is { } notNullValue
                                 ? (Object: obj, Value: notNullValue, PrimaryKey: primaryKeyProp.GetValue(notNullValue))
                                 : (default, default, default))
                         .Where(sel => sel.Value is not null && TypeHelpers.IsDefaultTypeValue(sel.PrimaryKey))
                         .Select(sel => (sel.Value, sel.Object))
                         .ToList();

                     return (inc, needToAddObjects);
                 }))
            if (objsNeededToAdd.Count != 0)
                foreach (var item in GetExecutableCollection(objsNeededToAdd.Select(o => o.Value).ToList(),
                             PropertyHelpers.GetRealType(include.PropertyInfo),
                             include.NextIncludes, primaryKeyValues =>
                             {
                                 var foreignKeyProp = EntityRelationshipHelper.GetForeignKeyProperty(
                                                          type,
                                                          PropertyHelpers.GetRealType(include.PropertyInfo),
                                                          Options.ForeignKeyPattern,
                                                          Options.ForeignKeyTypeReplacer) ??
                                                      throw new NotSupportedException(
                                                          "The Foreign Key Property was not found");

                                 for (int i = 0; i < primaryKeyValues.Count; i++)
                                     foreignKeyProp.SetValue(objsNeededToAdd[i].Object, primaryKeyValues[i]);
                             }))
                    yield return item;

        // Actual add happening here
        var ctorDict = typeof(DbSetCacheAddable<>).MakeGenericType(type)
            .GetConstructors()
            .FirstOrDefault(c => c.GetParameters()[5].ParameterType == typeof(Dictionary<string, Include>));
        var cacheAddable = ctorDict!.Invoke([DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper, null, null, null]);
        var instance = Activator.CreateInstance(typeof(AddRangeExecutor<>).MakeGenericType(type),
            [objects.ConvertToConcreteList(type), cacheAddable, afterAction]);

        yield return (instance as IAddRemoveExecutable)!;

        foreach (var (include, objs) in collectionIncludes.Select(inc =>
                 {
                     var primaryKeyProp =
                         EntityRelationshipHelper.GetPrimaryKeyProperty(
                             PropertyHelpers.GetRealType(inc.PropertyInfo), Options.PrimaryKeyPattern);

                     var needToAddObjects = objects
                         .SelectMany(obj =>
                             inc.PropertyInfo.GetValue(obj) is IEnumerable enumerable
                                 ? System.Exts.Extensions.ConvertToConcrete(enumerable,
                                     en => (Value: (object?)en, PrimaryKey: primaryKeyProp.GetValue(en),
                                         ForeignKey: typePrimaryKeyProp.GetValue(obj)))
                                 : [(null, null, null)])
                         .Where(sel => sel.Value is not null && TypeHelpers.IsDefaultTypeValue(sel.PrimaryKey))
                         .Select(sel => (sel.Value, sel.ForeignKey))
                         .ToList();

                     // Set foreign key
                     var foreignKeyProp = EntityRelationshipHelper.GetForeignKeyProperty(
                                              PropertyHelpers.GetRealType(inc.PropertyInfo),
                                              type,
                                              Options.ForeignKeyPattern,
                                              Options.ForeignKeyTypeReplacer) ??
                                          throw new NotSupportedException(
                                              "The Foreign Key Property was not found");

                     for (int i = 0; i < needToAddObjects.Count; i++)
                         foreignKeyProp.SetValue(needToAddObjects[i].Value, needToAddObjects[i].ForeignKey);

                     return (inc, needToAddObjects.Select(obj => obj.Value).ToList());
                 }))
            if (objs.Count != 0)
                foreach (var item in GetExecutableCollection(objs, PropertyHelpers.GetRealType(include.PropertyInfo),
                             include.NextIncludes))
                    yield return item;
    }

    public IThenIncludeExecutable<TEntity, TThen> Include<TThen>(Expression<Func<TEntity, TThen>> propertyExpression)
        where TThen : DvlSqlEntityBase
    {
        var propInfo = PropertyHelpers.GetPropertyInfo(propertyExpression);
        string includeKey = GenerateIncludeKey(propInfo.Name);
        var entityWrapper = Includes.TryGetValue(includeKey, out var include) ? include.Entity : null;
        if (entityWrapper == null)
        {
            var genericEntityWrapper = DvlEntityWrapper<TThen>.Create(NameProvider);
            entityWrapper = genericEntityWrapper.GetStruct();
            AddInclude(propInfo, entityWrapper);
        }
        else LastIncludedKey = includeKey;

        return new DbSetCacheAddableThenIncludable<TEntity, TThen>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper,
            Includes,
            LastIncludedKey!,
            InsertExpressionBuilder);
    }

    private void AddInclude(PropertyInfo propertyInfo, DvlEntityWrapper entityWrapper)
    {
        var include = new Include(propertyInfo, entityWrapper);
        Includes.TryAdd(propertyInfo.Name, include);
        if (InsertExpressionBuilder.DtoValues.Count > 0)
            InsertExpressionBuilder.VisitIncludeMap(include);
        LastIncludedKey = propertyInfo.Name;
    }

    public IThenIncludeExecutable<TEntity, TThen> Include<TThen>(Expression<Func<TEntity, IEnumerable<TThen>>> propertyExpression)
        where TThen : DvlSqlEntityBase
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

        return new DbSetCacheAddableThenIncludable<TEntity, TThen>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper,
            Includes,
            LastIncludedKey!,
            InsertExpressionBuilder);
    }

    protected string GenerateIncludeKey(string propertyName) =>
        $"{(LastIncludedKey == null ? string.Empty : $"{LastIncludedKey}/")}{propertyName}";

    private void AddCollectionInclude(PropertyInfo propertyInfo, DvlEntityWrapper entityWrapper)
    {
        var include = new Include(propertyInfo, entityWrapper, true, 1, cache: DvlSqlCache,
            nameProvider: NameProvider.GetNew(), dtoMapper: DtoMapper);
        Includes.TryAdd(propertyInfo.Name, include);
        if (InsertExpressionBuilder.DtoValues.Count > 0)
            InsertExpressionBuilder.VisitIncludeMap(include);
        LastIncludedKey = propertyInfo.Name;
    }
}

internal class DbSetCacheAddableThenIncludable<T1, T2>(
    IDvlSql sql,
    IDvlSqlCache cache,
    INameProvider nameProvider,
    DvlSqlDbContextOptions options,
    IDtoMapper dtoMapper,
    Dictionary<string, Include> includes,
    string lastIncludedKey,
    IInsertExpressionBuilder<T1> insertExpressionBuilder)
    : DbSetCacheAddable<T1>(sql, cache, nameProvider, options, dtoMapper, includes, insertExpressionBuilder,
            lastIncludedKey),
        IThenIncludeExecutable<T1, T2>
    where T1 : DvlSqlEntityBase
    where T2 : DvlSqlEntityBase
{
    public IThenIncludeExecutable<T1, TThen> ThenInclude<TThen>(Expression<Func<T2, TThen>> propertyExpression)
        where TThen : DvlSqlEntityBase
    {
        var propInfo = PropertyHelpers.GetPropertyInfo(propertyExpression);
        string includeKey = GenerateIncludeKey(propInfo.Name);
        var entityWrapper = Includes.TryGetValue(includeKey, out var include) ? include.Entity : null;
        if (entityWrapper == null)
        {
            entityWrapper = DvlEntityWrapper<TThen>.Create(NameProvider).GetStruct();

            //If this include is not happening after collection was involved in include chain
            if (Includes[LastIncludedKey!].Depth == 0)
            {
                AddThenInclude(propInfo, entityWrapper, includeKey);
            }
            else
            {
                var lastInclude = Includes[LastIncludedKey!];
                AddThenInclude(propInfo, entityWrapper, includeKey, lastInclude.FullSelectExpressionBuilder,
                    lastInclude.NameProvider);
            }
        }
        else LastIncludedKey = includeKey;

        return new DbSetCacheAddableThenIncludable<T1, TThen>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper,
            Includes,
            LastIncludedKey!,
            InsertExpressionBuilder);
    }

    public IThenIncludeExecutable<T1, TThen> ThenInclude<TThen>(
        Expression<Func<T2, IEnumerable<TThen>>> propertyExpression)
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

        return new DbSetCacheAddableThenIncludable<T1, TThen>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper,
            Includes,
            LastIncludedKey!,
            InsertExpressionBuilder);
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

        if (InsertExpressionBuilder.DtoValues.Count > 0)
            InsertExpressionBuilder.VisitIncludeMap(inc);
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

        if (InsertExpressionBuilder.DtoValues.Count > 0)
            InsertExpressionBuilder.VisitIncludeMap(inc);
    }
}