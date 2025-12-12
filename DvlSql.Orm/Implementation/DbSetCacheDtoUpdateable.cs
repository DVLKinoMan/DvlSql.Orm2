using System.Collections;
using System.Linq.Expressions;
using System.Reflection;
using DvlSql.Expressions;
using DvlSql.Orm.Extensions;
using static DvlSql.ExpressionHelpers;

namespace DvlSql.Orm.Implementation;

internal class DbSetCacheDtoUpdateable<TDto, T>(
    IDvlSql dvlSql,
    IDvlSqlCache dvlSqlCache,
    INameProvider nameProvider,
    IEnumerable<TDto> newValues,
    IIncludable<T> includable,
    DvlEntityWrapper<T> dvlEntityWrapper,
    DvlSqlDbContextOptions options,
    IDtoMapper dtoMapper)
    : IUpdateIncludeExecutable<T>
    where TDto : DvlDtoBase<T>
    where T : DvlSqlEntityBase
{
    protected readonly IEnumerable<TDto> NewValues = newValues;
    protected readonly IDvlSql DvlSql = dvlSql;
    protected readonly IDvlSqlCache DvlSqlCache = dvlSqlCache;
    protected readonly INameProvider NameProvider = nameProvider;
    protected readonly DvlSqlDbContextOptions Options = options;
    protected readonly IDtoMapper DtoMapper = dtoMapper;

    // private readonly List<IAddRemoveExecutable> _addRemoveExecutables = [];

    public async Task<List<object>> ExecuteAsync(IDvlSqlConnection? dvlSqlConnection = null, int? timeout = default,
        CancellationToken cancellationToken = default)
    {
        var primaryKeyProp = EntityRelationshipHelper.GetPrimaryKeyProperty<T>(Options.PrimaryKeyPattern);

        var oldValues = await includable
            .Where(GetBinaryExpression())
            .ToListAsync<TDto>(timeout, token: cancellationToken);

        bool needToCommit = false;
        if (dvlSqlConnection == null)
        {
            dvlSqlConnection = await DvlSql.BeginTransactionAsync(cancellationToken);
            needToCommit = true;
        }

        List<object> result;
        try
        {
            result = [];
            foreach (var executable in GetExecutableIncludes(NewValues.ToList(), oldValues!,
                         includable.GetRootIncludes()))
                result.AddRange(await executable.ExecuteAsync(dvlSqlConnection, timeout, cancellationToken));

            if (needToCommit)
                await DvlSql.SetConnection(dvlSqlConnection)
                    .CommitAsync(cancellationToken);
        }
        catch
        {
            if (needToCommit)
                await DvlSql.SetConnection(dvlSqlConnection)
                    .RollbackAsync(cancellationToken);

            throw;
        }

        return result;

        DvlSqlBinaryExpression GetBinaryExpression() =>
            primaryKeyProp.PropertyType switch
            {
                { } t when t == typeof(string) => InExp(
                    $"{NameProvider.GetName(dvlEntityWrapper)}.{NameProvider.GetPrimitiveMemberName(primaryKeyProp)}",
                    NewValues.Select(val => ConstantExp(primaryKeyProp.GetValue(val))).ToArray()),
                { } t when t == typeof(int) => InExp(
                    $"{NameProvider.GetName(dvlEntityWrapper)}.{NameProvider.GetPrimitiveMemberName(primaryKeyProp)}",
                    NewValues.Select(val => ConstantExp(primaryKeyProp.GetValue(val))).ToArray()),
                { } t when t == typeof(long) => InExp(
                    $"{NameProvider.GetName(dvlEntityWrapper)}.{NameProvider.GetPrimitiveMemberName(primaryKeyProp)}",
                    NewValues.Select(val => ConstantExp(primaryKeyProp.GetValue(val))).ToArray()),
                { } t when t == typeof(Guid) => InExp(
                    $"{NameProvider.GetName(dvlEntityWrapper)}.{NameProvider.GetPrimitiveMemberName(primaryKeyProp)}",
                    NewValues.Select(val => ConstantExp(primaryKeyProp.GetValue(val))).ToArray()),
                _ => throw new InvalidOperationException(
                    $"The primary key property {primaryKeyProp.Name} is not supported.")
            };
    }

    public IUpdateThenIncludeExecutable<T, TThen> Include<TThen>(Expression<Func<T, TThen>> propertyExpression) where TThen : DvlSqlEntityBase
    { 
        var include = includable.Include(propertyExpression);
        return new DtoUpdateThenIncludeExecutable<TDto, T, TThen>(DvlSql, DvlSqlCache, NameProvider, NewValues, include,
            dvlEntityWrapper,
            Options, DtoMapper);
    }

    public IUpdateThenIncludeExecutable<T, TThen> Include<TThen>(Expression<Func<T, TThen>> propertyExpression, params Expression<Func<TThen, DvlSqlEntityBase>>[] removeProperties) where TThen : DvlSqlEntityBase
    {
        throw new NotImplementedException();
    }

    public IUpdateThenIncludeExecutable<T, TThen> Include<TThen>(Expression<Func<T, IEnumerable<TThen>>> propertyExpression) where TThen : DvlSqlEntityBase
    {
        var include = includable.Include(propertyExpression);
        return new DtoUpdateThenIncludeExecutable<TDto, T, TThen>(DvlSql, DvlSqlCache, NameProvider, NewValues, include,
            dvlEntityWrapper,
            Options, DtoMapper);
    }

    public IUpdateThenIncludeExecutable<T, TThen> Include<TThen>(Expression<Func<T, IEnumerable<TThen>>> propertyExpression, params Expression<Func<TThen, DvlSqlEntityBase>>[] removeProperties) where TThen : DvlSqlEntityBase
    {
        throw new NotImplementedException();
    }

    protected IEnumerable<IAddRemoveExecutable> GetExecutableIncludes(List<TDto> newValues, List<TDto> oldValues,
        List<Include> includes)
    {
         var primaryKeyProp = EntityRelationshipHelper.GetPrimaryKeyProperty<T>(Options.PrimaryKeyPattern);
        var (newValuesToAdd, newValuesToUpdate) = newValues
            .Select(n => (Key: primaryKeyProp.GetValue(n), Value: n))
            .PartitionByPredicate(n => TypeHelpers.IsDefaultTypeValue(n.Key));
        var oldValuesDict = oldValues.ToDictionary(n => primaryKeyProp.GetValue(n)!);

        if (newValuesToAdd.Count > 0)
        {
            var cacheAddable = new DbSetCacheAddable<T>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper, includes);
            yield return new AddRangeExecutor<T>(newValuesToAdd.Select(v => v.Value), cacheAddable);
        }

        var dictIncludes = includes.ToDictionary(i => i.PropertyInfo);

        // This values foreign keys should not be updateable
        var foreignKeyUpdates = new HashSet<(PropertyInfo foreignKeyProp, object key, T value)>();

        foreach (var notPrimProp in PropertyHelpers.NotPrimitiveProperties<T>())
        {
            if (!dictIncludes.ContainsKey(notPrimProp))
                break;

            if (notPrimProp.IsIEnumerable())
                foreach (var item in HandleCollection(notPrimProp))
                    yield return item;
            else
                foreach (var item in HandleNotPrimitive(notPrimProp))
                    yield return item;
        }

        foreach (var primProp in PropertyHelpers.PrimitiveProperties<T>())
        foreach (var (key, newValue) in newValuesToUpdate)
            if (!foreignKeyUpdates.Contains((primProp, key!, newValue)))
                HandlePrimitive(primProp, key!, newValue);

        foreach (var (_, val) in _updateableSettablesDict)
            yield return val;

        _updateableSettablesDict.Clear();

        void HandlePrimitive(PropertyInfo prop, object key, T newValue)
        {
            var propNewValue = prop.GetValue(newValue);
            var oldValue = oldValuesDict.GetValueOrDefault(key);
            var propOldValue = prop.GetValue(oldValue);
            if (TypeHelpers.AreNotEqual(propNewValue, propOldValue))
            {
                // var paramType = (propNewValue ?? propOldValue)!.GetType();
                // Calling set method with reflection
                ReflectionHelpers.CallGenericMethod(GetUpdateSettable(newValue),
                    nameof(DbSetCacheUpdateableSettable<T>.Set), 
                    m => m.GetParameters()[0].ParameterType == typeof(PropertyInfo), [prop.PropertyType], prop,
                    propNewValue);
            }

            DbSetCacheUpdateableSettable<T> GetUpdateSettable(T value)
            {
                _updateableSettablesDict.TryAdd(value,
                    new DbSetCacheUpdateableSettable<T>(value, DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper));
                return _updateableSettablesDict[value];
            }
        }

        IEnumerable<IAddRemoveExecutable> HandleCollection(PropertyInfo prop)
        {
            var propRealType = PropertyHelpers.GetRealType(prop);
            var propPrimaryKeyProp =
                EntityRelationshipHelper.GetPrimaryKeyProperty(propRealType, Options.PrimaryKeyPattern);
            var nextIncludes = dictIncludes.TryGetValue(prop, out var include) ? include.NextIncludes : null;

            var cacheRemovable = Activator.CreateInstance(
                typeof(DbSetCacheRemovable<>).MakeGenericType(propRealType),
                [
                    DvlSql, DvlSqlCache, NameProvider, DtoMapper, Options, null, null, null
                ]);

            var closedType = typeof(DbSetCacheAddable<>).MakeGenericType(propRealType);
            var ctorDict = closedType
                .GetConstructors()
                .FirstOrDefault(c => c.GetParameters()[4].ParameterType == typeof(List<Include>));
            var cacheAddable = ctorDict!.Invoke([DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper, nextIncludes, null, null]);

            var cacheUpdatable = Activator.CreateInstance(
                typeof(DbSetCacheUpdateableWithIncludes<>).MakeGenericType(propRealType),
                [
                    DvlSql, DvlSqlCache, NameProvider, nextIncludes, Options
                ]);

            var removeRangeObjects = new List<object>();
            var addRangeObjects = new List<object>();
            var updateRangeNewObjects = new List<object>();
            var updateRangeOldObjects = new List<object>();

            Action<List<object>> removeAfterAction = _ => { },
                addAfterAction = _ => { };
            // updateAfterAction = _ => { };

            foreach (var (key, newValue) in newValuesToUpdate)
            {
                var oldValue = oldValuesDict.GetValueOrDefault(key!);
                var newPropValue = prop.GetValue(newValue);
                var oldPropValue = prop.GetValue(oldValue);

                if (newPropValue is null && oldPropValue is IEnumerable enumerableNotNullOldValue)
                {
                    if (prop.GetAttribute<RemoveCascadeAttribute>() is not null)
                        removeRangeObjects.AddRange(EnumerableHelpers.ConvertToIEnumerable(enumerableNotNullOldValue));
                }
                else if (oldPropValue is null && newPropValue is IEnumerable notNullNewValues)
                {
                    var enumerableObjList = EnumerableHelpers.ConvertToObjectList(notNullNewValues);
                    var (addValuesObjList, updateValuesObjList) = enumerableObjList.PartitionByPredicate(obj =>
                        TypeHelpers.IsDefaultTypeValue(propPrimaryKeyProp.GetValue(obj)));

                    var foreignKeyProp = EntityRelationshipHelper.GetForeignKeyProperty(propRealType, typeof(T),
                                             Options.ForeignKeyPattern, Options.ForeignKeyTypeReplacer) ??
                                         throw new InvalidOperationException("Foreign key property not found.");
                    var primaryKeyValue = primaryKeyProp.GetValue(newValue);

                    //Setting foreign keys for added values
                    foreach (var objValue in addValuesObjList)
                        foreignKeyProp.SetValue(objValue, primaryKeyValue);

                    addRangeObjects.AddRange(addValuesObjList);

                    //todo: call DbSetCacheUpdatable for updateValuesObjList
                }
                else if (newPropValue is not null && oldPropValue is not null)
                {
                    updateRangeNewObjects.AddRange(
                        EnumerableHelpers.ConvertToIEnumerable((newPropValue as IEnumerable)!));
                    updateRangeOldObjects.AddRange(
                        EnumerableHelpers.ConvertToIEnumerable((oldPropValue as IEnumerable)!));
                }
            }

            if (removeRangeObjects.Count > 0)
                yield return (Activator.CreateInstance(
                    typeof(RemoveRangeExecutor<>).MakeGenericType(propRealType),
                    [
                        EnumerableHelpers.ConvertToConcreteList(removeRangeObjects, propRealType), cacheRemovable,
                        removeAfterAction
                    ]) as IAddRemoveExecutable)!;

            if (addRangeObjects.Count > 0)
                yield return (Activator.CreateInstance(
                    typeof(AddRangeExecutor<>).MakeGenericType(propRealType),
                    [
                        EnumerableHelpers.ConvertToConcreteList(addRangeObjects, propRealType), cacheAddable,
                        addAfterAction
                    ]) as IAddRemoveExecutable)!;

            if (updateRangeNewObjects.Count > 0 || updateRangeOldObjects.Count > 0)
                yield return (Activator.CreateInstance(
                        typeof(UpdateRangeExecutor<>).MakeGenericType(propRealType),
                        [
                            EnumerableHelpers.ConvertToConcreteList(updateRangeNewObjects, propRealType),
                            EnumerableHelpers.ConvertToConcreteList(updateRangeOldObjects, propRealType), cacheUpdatable
                        ]) as //updateAfterAction
                    IAddRemoveExecutable)!;
        }

        IEnumerable<IAddRemoveExecutable> HandleNotPrimitive(PropertyInfo prop)
        {
            //check if foreign key was changed and don't handle if yes

            var propRealType = PropertyHelpers.GetRealType(prop);
            var propPrimaryKeyProp =
                EntityRelationshipHelper.GetPrimaryKeyProperty(propRealType, Options.PrimaryKeyPattern);
            var nextIncludes = dictIncludes.TryGetValue(prop, out var include) ? include.NextIncludes : null;

            var cacheRemovable = Activator.CreateInstance(
                typeof(DbSetCacheRemovable<>).MakeGenericType(propRealType),
                [
                    DvlSql, DvlSqlCache, NameProvider, DtoMapper, Options, null, null, null
                ]);

            var closedType = typeof(DbSetCacheAddable<>).MakeGenericType(propRealType);
            var ctorDict = closedType
                .GetConstructors()
                .FirstOrDefault(c => c.GetParameters()[4].ParameterType == typeof(List<Include>));
            var cacheAddable = ctorDict!.Invoke([DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper, nextIncludes, null, null]);

            var cacheUpdatable = Activator.CreateInstance(
                typeof(DbSetCacheUpdateableWithIncludes<>).MakeGenericType(propRealType),
                [
                    DvlSql, DvlSqlCache, NameProvider, nextIncludes, Options
                ]);

            var removeRangeObjects = new List<object>();
            var addRangeObjects = new List<object>();
            var updateRangeNewObjects = new List<object>();
            var updateRangeOldObjects = new List<object>();

            Action<List<object>> addAfterAction = _ => { };
            // updateAfterAction = _ => { };

            foreach (var (key, newValue) in newValuesToUpdate)
            {
                var newPropValue = prop.GetValue(newValue);
                var oldValue = oldValuesDict.GetValueOrDefault(key!);
                var oldPropValue = prop.GetValue(oldValue);

                if (newPropValue is null && oldPropValue is { } notNullOldValue)
                {
                    //update in current entity
                    var foreignKeyProp = EntityRelationshipHelper.GetForeignKeyProperty(typeof(T), propRealType,
                                             Options.ForeignKeyPattern,
                                             Options.ForeignKeyTypeReplacer) ??
                                         throw new InvalidOperationException("Foreign key property not found.");
                    foreignKeyProp.SetValue(newValue, null);

                    if (prop.GetAttribute<RemoveCascadeAttribute>() is not null)
                    {
                        removeRangeObjects.Add(notNullOldValue);
                        foreignKeyUpdates.Add((foreignKeyProp, key!, newValue));
                    }
                }
                else if (newPropValue is { } notNullNewValue &&
                         propPrimaryKeyProp.GetValue(notNullNewValue) is { } propPrimaryKeyValue &&
                         TypeHelpers.IsDefaultTypeValue(propPrimaryKeyValue))
                {
                    int indexInAddedValues = addRangeObjects.Count;
                    addRangeObjects.Add(notNullNewValue);

                    //Action for updating current entity foreign key after insertion
                    addAfterAction += primaryKeyValues =>
                    {
                        var foreignKeyProp = EntityRelationshipHelper.GetForeignKeyProperty(typeof(T), propRealType,
                                                 Options.ForeignKeyPattern,
                                                 Options.ForeignKeyTypeReplacer) ??
                                             throw new InvalidOperationException("Foreign key property not found.");
                        foreignKeyProp.SetValue(newValue, primaryKeyValues[indexInAddedValues]);
                    };
                }
                else if (newPropValue is not null && oldPropValue is not null)
                {
                    updateRangeNewObjects.Add(newPropValue!);
                    updateRangeOldObjects.Add(oldPropValue!);
                }
            }

            if (foreignKeyUpdates.Count > 0)
            {
                foreach (var (foreignKeyProp, key, value) in foreignKeyUpdates)
                    HandlePrimitive(foreignKeyProp, key, value);

                foreach (var (_, val) in _updateableSettablesDict)
                    yield return val;

                _updateableSettablesDict.Clear();
            }

            if (removeRangeObjects.Count > 0)
                yield return (Activator.CreateInstance(
                    typeof(RemoveRangeExecutor<>).MakeGenericType(propRealType),
                    [
                        EnumerableHelpers.ConvertToConcreteList(removeRangeObjects, propRealType), cacheRemovable,
                        null
                    ]) as IAddRemoveExecutable)!;

            if (addRangeObjects.Count > 0)
                yield return (Activator.CreateInstance(
                    typeof(AddRangeExecutor<>).MakeGenericType(propRealType),
                    [
                        EnumerableHelpers.ConvertToConcreteList(addRangeObjects, propRealType), cacheAddable,
                        addAfterAction
                    ]) as IAddRemoveExecutable)!;

            if (updateRangeNewObjects.Count > 0 || updateRangeOldObjects.Count > 0)
                yield return (Activator.CreateInstance(
                        typeof(UpdateRangeExecutor<>).MakeGenericType(propRealType),
                        [
                            EnumerableHelpers.ConvertToConcreteList(updateRangeNewObjects, propRealType),
                            EnumerableHelpers.ConvertToConcreteList(updateRangeOldObjects, propRealType),
                            cacheUpdatable
                        ]) as //updateAfterAction
                    IAddRemoveExecutable)!;
        }
    }
}

internal class DtoUpdateThenIncludeExecutable<TDto, T1, T2>(
    IDvlSql dvlSql,
    IDvlSqlCache dvlSqlCache,
    INameProvider nameProvider,
    IEnumerable<TDto> newValues,
    IThenIncludable<T1, T2> thenIncludable,
    DvlEntityWrapper<T1> dvlEntityWrapper,
    DvlSqlDbContextOptions options,
    IDtoMapper dtoMapper
) : DbSetCacheDtoUpdateable<TDto, T1>(dvlSql, dvlSqlCache, nameProvider, newValues, thenIncludable, dvlEntityWrapper, options,
        dtoMapper),
    IUpdateThenIncludeExecutable<T1, T2>
    where TDto : DvlDtoBase<T1>
    where T1 : DvlSqlEntityBase
    where T2 : DvlSqlEntityBase
{
    public IUpdateThenIncludeExecutable<T1, TThen> ThenInclude<TThen>(Expression<Func<T2, TThen>> propertyExpression)
        where TThen : DvlSqlEntityBase
    {
        var thenInclude = thenIncludable.ThenInclude(propertyExpression);
        return new DtoUpdateThenIncludeExecutable<TDto, T1, TThen>(DvlSql, DvlSqlCache, NameProvider, NewValues, thenInclude,
            dvlEntityWrapper, Options, DtoMapper);
    }

    public IUpdateThenIncludeExecutable<T1, TThen> ThenInclude<TThen>(Expression<Func<T2, TThen>> propertyExpression,
        params Expression<Func<TThen, DvlSqlEntityBase>>[] removeProperties) where TThen : DvlSqlEntityBase
    {
        throw new NotImplementedException();
    }

    public IUpdateThenIncludeExecutable<T1, TThen> ThenInclude<TThen>(
        Expression<Func<T2, IEnumerable<TThen>>> propertyExpression) where TThen : DvlSqlEntityBase
    {
        var thenInclude = thenIncludable.ThenInclude(propertyExpression);
        return new DtoUpdateThenIncludeExecutable<TDto, T1, TThen>(DvlSql, DvlSqlCache, NameProvider, NewValues, thenInclude,
            dvlEntityWrapper, Options, DtoMapper);
    }

    public IUpdateThenIncludeExecutable<T1, TThen> ThenInclude<TThen>(
        Expression<Func<T2, IEnumerable<TThen>>> propertyExpression,
        params Expression<Func<TThen, DvlSqlEntityBase>>[] removeProperties) where TThen : DvlSqlEntityBase
    {
        throw new NotImplementedException();
    }
}