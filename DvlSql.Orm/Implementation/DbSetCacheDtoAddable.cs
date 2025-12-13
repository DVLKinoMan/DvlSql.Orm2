using System.Collections;
using System.Linq.Expressions;
using System.Reflection;
using DvlSql.Orm.Extensions;

namespace DvlSql.Orm.Implementation;

internal class DbSetCacheDtoAddable<TDto, T> : IIncludeExecutable<T>
    where TDto : DvlDtoBase<T>
    where T : DvlSqlEntityBase
{
    protected readonly IDvlSql DvlSql;
    protected readonly IDvlSqlCache DvlSqlCache;
    protected readonly INameProvider NameProvider;
    protected readonly DvlSqlDbContextOptions Options;
    protected readonly IDtoMapper DtoMapper;
    protected readonly IInsertExpressionBuilder<T> InsertExpressionBuilder;

    protected readonly Dictionary<string, Include> Includes;

    protected string? LastIncludedKey { get; set; }

    public DbSetCacheDtoAddable(IDvlSql sql, IDvlSqlCache cache, INameProvider nameProvider,
        DvlSqlDbContextOptions options,
        IDtoMapper dtoMapper,
        Dictionary<string, Include>? includes = null,
        IInsertExpressionBuilder<T>? insertExpressionBuilder = null,
        string? lastIncludedKey = null)
    {
        DvlSql = sql;
        DvlSqlCache = cache;
        NameProvider = nameProvider;
        Options = options;
        DtoMapper = dtoMapper;
        InsertExpressionBuilder = insertExpressionBuilder ??
                                  IInsertExpressionBuilder<T>.CreateDefault(sql, DvlSqlCache, nameProvider,
                                      dtoMapper, options);
        Includes = includes ?? [];
        LastIncludedKey = lastIncludedKey;
    }

    // public DbSetCacheDtoAddable(IDvlSql sql, IDvlSqlCache cache, INameProvider nameProvider,
    //     DvlSqlDbContextOptions options,
    //     IDtoMapper dtoMapper,
    //     List<Include> includes,
    //     IInsertExpressionBuilder<T>? insertExpressionBuilder = null,
    //     string? lastIncludedKey = null) : this(sql, cache, nameProvider, options, dtoMapper,
    //     (Dictionary<string, Include>?)null,
    //     insertExpressionBuilder, lastIncludedKey)
    // {
    //     Includes = includes.ToDictionary(inc =>
    //         GenerateIncludeKey(inc.PropertyInfo.Name)); // Inside includes will not be in this dictionary keys
    // }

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
                         EnumerableHelpers.ConvertToObjectList(InsertExpressionBuilder.DtoValues),
                         TypeHelpers.GetRealType(typeof(TDto)),
                         TypeHelpers.GetRealType(typeof(T)),
                         Includes.Values.Where(inc => inc.IsRoot).ToList(),
                         primaryKeyValues =>
                         {
                             var primaryKeyProp =
                                 EntityRelationshipHelper.GetPrimaryKeyProperty<T>(Options.PrimaryKeyPattern) ??
                                 throw new NotSupportedException(
                                     "The Primary Key Property was not found");
                             var dtoPrimaryKeyProp =
                                 DtoMapper.GetDtoPropertyForEntityProperty(typeof(TDto), primaryKeyProp)
                                 ?? throw new InvalidOperationException(
                                     $"Couldn't find Primary Key Property in dto: {typeof(TDto).Name}");

                             for (int i = 0; i < primaryKeyValues.Count; i++)
                                 dtoPrimaryKeyProp.SetValue(InsertExpressionBuilder.DtoValues[i], primaryKeyValues[i]);
                         }))
                result.AddRange(await executable.ExecuteAsync(connection, timeout, cancellationToken));
        }

        if (needToCommit)
            await connection.CommitAsync(cancellationToken);

        return result;
    }

    private IEnumerable<IAddRemoveExecutable> GetExecutableCollection(List<object> dtoObjects, Type dtoType,
        Type entityType,
        List<Include>? includes = null,
        Action<List<object>>? afterAction = null)
    {
        // var dictIncludes = includes?.ToDictionary(i => i.PropertyInfo) ?? [];

        var (collectionIncludes, notCollectionIncludes) =
            includes?.PartitionByPredicate(inc => inc.IsCollection) ?? default;

        foreach (var (include, dtoProp, objsNeededToAdd) in notCollectionIncludes.Select(inc =>
                 {
                     var primaryKeyProp =
                         EntityRelationshipHelper.GetPrimaryKeyProperty(
                             PropertyHelpers.GetRealType(inc.PropertyInfo), Options.PrimaryKeyPattern);
                     var dtoPrimaryKeyProp = DtoMapper.GetDtoPropertyForEntityProperty(typeof(TDto), primaryKeyProp)
                                             ?? throw new InvalidOperationException(
                                                 $"Couldn't find Primary Key Property in dto: {typeof(TDto).Name}");
                     var prop = inc.PropertyInfo;
                     var dtoProp = DtoMapper.GetDtoPropertyForEntityProperty(typeof(TDto), prop)
                                   ?? throw new InvalidOperationException(
                                       $"Couldn't find Property: {inc.PropertyInfo.Name} in dto: {typeof(TDto).Name}");

                     var needToAddObjects = dtoObjects
                         .Select(obj =>
                             dtoProp.GetValue(obj) is { } notNullValue
                                 ? (Object: obj, Value: notNullValue,
                                     PrimaryKey: dtoPrimaryKeyProp.GetValue(notNullValue))
                                 : (default, default, default))
                         .Where(sel => sel.Value is not null && TypeHelpers.IsDefaultTypeValue(sel.PrimaryKey))
                         .Select(sel => (sel.Value, sel.Object))
                         .ToList();

                     return (inc, dtoProp, needToAddObjects);
                 }))
            if (objsNeededToAdd.Count != 0)
                foreach (var item in GetExecutableCollection(objsNeededToAdd.Select(o => o.Value).ToList(),
                             PropertyHelpers.GetRealType(dtoProp),
                             PropertyHelpers.GetRealType(include.PropertyInfo),
                             include.NextIncludes,
                             primaryKeyValues =>
                             {
                                 var foreignKeyProp = EntityRelationshipHelper.GetForeignKeyProperty(
                                                          entityType,
                                                          PropertyHelpers.GetRealType(include.PropertyInfo),
                                                          Options.ForeignKeyPattern,
                                                          Options.ForeignKeyTypeReplacer) ??
                                                      throw new NotSupportedException(
                                                          "The Foreign Key Property was not found");
                                 var dtoForeignKeyProp =
                                     DtoMapper.GetDtoPropertyForEntityProperty(dtoType, foreignKeyProp)
                                     ?? throw new InvalidOperationException("Foreign key dto property was not found");

                                 for (int i = 0; i < primaryKeyValues.Count; i++)
                                     dtoForeignKeyProp.SetValue(objsNeededToAdd[i].Object, primaryKeyValues[i]);
                             }))
                    yield return item;

        // Actual add happening here
        var ctorDict = typeof(DbSetCacheAddable<>).MakeGenericType(entityType)
            .GetConstructors()
            .FirstOrDefault(c => c.GetParameters()[5].ParameterType == typeof(Dictionary<string, Include>));
        var cacheAddable = ctorDict!.Invoke([DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper, null, null, null]);
        var instance = Activator.CreateInstance(typeof(AddDtoRangeExecutor<,>).MakeGenericType(dtoType, entityType),
            [dtoObjects.ConvertToConcreteList(dtoType), cacheAddable, afterAction]);

        yield return (instance as IAddRemoveExecutable)!;

        foreach (var (include, dtoProp, objs) in collectionIncludes.Select(inc =>
                 {
                     var primaryKeyProp =
                         EntityRelationshipHelper.GetPrimaryKeyProperty(
                             PropertyHelpers.GetRealType(inc.PropertyInfo), Options.PrimaryKeyPattern);
                     var prop = inc.PropertyInfo;
                     var dtoProp = DtoMapper.GetDtoPropertyForEntityProperty(dtoType, prop)
                                   ?? throw new InvalidOperationException(
                                       $"Couldn't find Property: {inc.PropertyInfo.Name} in dto: {dtoType.Name}");
                     var dtoPrimaryKeyProp =
                         DtoMapper.GetDtoPropertyForEntityProperty(PropertyHelpers.GetRealType(dtoProp), primaryKeyProp)
                         ?? throw new InvalidOperationException(
                             $"Couldn't find Primary Key Property in dto: {typeof(TDto).Name}");
                     var dtoTypePrimaryKeyProp =
                         EntityRelationshipHelper.GetPrimaryKeyProperty(dtoType, Options.PrimaryKeyPattern);

                     var needToAddObjects = dtoObjects
                         .SelectMany(obj =>
                             dtoProp.GetValue(obj) is IEnumerable enumerable
                                 ? EnumerableHelpers.ConvertToConcrete(enumerable,
                                     en => (Value: (object?)en, PrimaryKey: dtoPrimaryKeyProp.GetValue(en),
                                         ForeignKey: dtoTypePrimaryKeyProp.GetValue(obj)))
                                 : [(null, null, null)])
                         .Where(sel => sel.Value is not null && TypeHelpers.IsDefaultTypeValue(sel.PrimaryKey))
                         .Select(sel => (sel.Value, sel.ForeignKey))
                         .ToList();

                     // Set foreign key

                     var foreignKeyProp = EntityRelationshipHelper.GetForeignKeyProperty(
                                              PropertyHelpers.GetRealType(inc.PropertyInfo),
                                              entityType,
                                              Options.ForeignKeyPattern,
                                              Options.ForeignKeyTypeReplacer) ??
                                          throw new NotSupportedException(
                                              "The Foreign Key Property was not found");
                     var dtoForeignKeyProp =
                         DtoMapper.GetDtoPropertyForEntityProperty(PropertyHelpers.GetRealType(dtoProp), foreignKeyProp)
                         ?? throw new InvalidOperationException("Foreign key dto property was not found");

                     for (int i = 0; i < needToAddObjects.Count; i++)
                         dtoForeignKeyProp.SetValue(needToAddObjects[i].Value, needToAddObjects[i].ForeignKey);

                     return (inc, dtoProp, needToAddObjects.Select(obj => obj.Value).ToList());
                 }))
            if (objs.Count != 0)
                foreach (var item in GetExecutableCollection(objs,
                             PropertyHelpers.GetRealType(dtoProp),
                             PropertyHelpers.GetRealType(include.PropertyInfo),
                             include.NextIncludes))
                    yield return item;
    }

    public IThenIncludeExecutable<T, TThen> Include<TThen>(Expression<Func<T, TThen>> propertyExpression)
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

        return new DbSetCacheDtoAddableThenIncludable<TDto, T, TThen>(DvlSql, DvlSqlCache, NameProvider, Options,
            DtoMapper,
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

    public IThenIncludeExecutable<T, TThen> Include<TThen>(Expression<Func<T, IEnumerable<TThen>>> propertyExpression)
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

        return new DbSetCacheDtoAddableThenIncludable<TDto, T, TThen>(DvlSql, DvlSqlCache, NameProvider, Options,
            DtoMapper,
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

internal class DbSetCacheDtoAddableThenIncludable<TDto, T1, T2>(
    IDvlSql sql,
    IDvlSqlCache cache,
    INameProvider nameProvider,
    DvlSqlDbContextOptions options,
    IDtoMapper dtoMapper,
    Dictionary<string, Include> includes,
    string lastIncludedKey,
    IInsertExpressionBuilder<T1> insertExpressionBuilder)
    : DbSetCacheDtoAddable<TDto, T1>(sql, cache, nameProvider, options, dtoMapper, includes, insertExpressionBuilder,
            lastIncludedKey),
        IThenIncludeExecutable<T1, T2>
    where TDto : DvlDtoBase<T1>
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

        return new DbSetCacheDtoAddableThenIncludable<TDto, T1, TThen>(DvlSql, DvlSqlCache, NameProvider, Options,
            DtoMapper,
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

        return new DbSetCacheDtoAddableThenIncludable<TDto, T1, TThen>(DvlSql, DvlSqlCache, NameProvider, Options,
            DtoMapper,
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