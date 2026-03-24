using System.Collections;
using System.Reflection;
using DvlSql.Orm.Extensions;

namespace DvlSql.Orm.Implementation;

internal abstract class DbSetCacheUpdateableBase<T>(
    IDvlSql dvlSql,
    IDvlSqlCache dvlSqlCache,
    INameProvider nameProvider,
    DvlSqlDbContextOptions options,
    IDtoMapper dtoMapper)
    where T : DvlSqlEntityBase
{
    protected readonly IDvlSql DvlSql = dvlSql;
    protected readonly IDvlSqlCache DvlSqlCache = dvlSqlCache;
    protected readonly INameProvider NameProvider = nameProvider;
    protected readonly DvlSqlDbContextOptions Options = options;
    protected readonly IDtoMapper DtoMapper = dtoMapper;
    private readonly Dictionary<T, DbSetCacheUpdateableSettable<T>> _updateableSettablesDict = [];

    protected IEnumerable<IAddRemoveExecutable> GetExecutableIncludes(List<T> newValues, List<T> oldValues,
        List<Include> includes)
    {
        var primaryKeyProp = EntityRelationshipHelper.GetPrimaryKeyProperty<T>(Options.PrimaryKeyPattern);
        var oldValuesDict = oldValues.ToDictionary(n => primaryKeyProp.GetValue(n)!);
        var notToRemovePrimaryKeyProps = new HashSet<object>();
        var (newValuesToAdd, newValuesToUpdate) = newValues
            .Select(n =>
            {
                var key = primaryKeyProp.GetValue(n);
                notToRemovePrimaryKeyProps.Add(key!);
                return (Key: key, Value: n);
            })
            .PartitionByPredicate(n => TypeHelpers.IsDefaultTypeValue(n.Key) || !oldValuesDict.ContainsKey(n.Key!));

        if (newValuesToAdd.Count > 0)
        {
            var cacheAddable =
                new DbSetCacheAddable<T>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper, includes);
            yield return new AddRangeExecutor<T>(newValuesToAdd.Select(v => v.Value), cacheAddable);
        }

        var valuesToRemove = oldValuesDict
            .Where(o => !notToRemovePrimaryKeyProps.Contains(o.Key))
            .Select(o => o.Value)
            .ToList();
        if (valuesToRemove.Count > 0)
        {
            //note: not passing includes to remove and can in future maybe
            var cacheRemovable =
                new DbSetCacheRemovable<T>(DvlSql, DvlSqlCache, NameProvider, DtoMapper, Options, null);
            yield return new RemoveRangeExecutor<T>(valuesToRemove, cacheRemovable);
        }

        var dictIncludes = includes.ToDictionary(i => i.PropertyInfo);

        // This values foreign keys should not be updateable
        var foreignKeyUpdates = new HashSet<(PropertyInfo foreignKeyProp, object key, T value)>();

        foreach (var notPrimProp in PropertyHelpers.NotPrimitiveProperties<T>())
        {
            if (!dictIncludes.ContainsKey(notPrimProp))
                continue;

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
                .FirstOrDefault(c => c.GetParameters()[5].ParameterType == typeof(List<Include>));
            var cacheAddable = ctorDict!.Invoke([
                DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper, nextIncludes, null, null
            ]);

            var cacheUpdatable = Activator.CreateInstance(
                typeof(DbSetCacheUpdateableWithIncludes<>).MakeGenericType(propRealType),
                [
                    DvlSql, DvlSqlCache, NameProvider, nextIncludes, Options, DtoMapper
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
                        removeRangeObjects.AddRange(System.Exts.Extensions.ConvertToIEnumerable(enumerableNotNullOldValue));
                }
                else if (oldPropValue is null && newPropValue is IEnumerable notNullNewValues)
                {
                    var enumerableObjList = System.Exts.Extensions.ConvertToObjectList(notNullNewValues);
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
                        System.Exts.Extensions.ConvertToIEnumerable((newPropValue as IEnumerable)!));
                    updateRangeOldObjects.AddRange(
                        System.Exts.Extensions.ConvertToIEnumerable((oldPropValue as IEnumerable)!));
                }
            }

            if (removeRangeObjects.Count > 0)
                yield return (Activator.CreateInstance(
                    typeof(RemoveRangeExecutor<>).MakeGenericType(propRealType),
                    [
                        System.Exts.Extensions.ConvertToConcreteList(removeRangeObjects, propRealType), cacheRemovable,
                        removeAfterAction
                    ]) as IAddRemoveExecutable)!;

            if (addRangeObjects.Count > 0)
                yield return (Activator.CreateInstance(
                    typeof(AddRangeExecutor<>).MakeGenericType(propRealType),
                    [
                        System.Exts.Extensions.ConvertToConcreteList(addRangeObjects, propRealType), cacheAddable,
                        addAfterAction
                    ]) as IAddRemoveExecutable)!;

            if (updateRangeNewObjects.Count > 0 || updateRangeOldObjects.Count > 0)
                yield return (Activator.CreateInstance(
                        typeof(UpdateRangeExecutor<>).MakeGenericType(propRealType),
                        [
                            System.Exts.Extensions.ConvertToConcreteList(updateRangeNewObjects, propRealType),
                            System.Exts.Extensions.ConvertToConcreteList(updateRangeOldObjects, propRealType), cacheUpdatable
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
                .FirstOrDefault(c => c.GetParameters()[5].ParameterType == typeof(List<Include>));
            var cacheAddable = ctorDict!.Invoke([
                DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper, nextIncludes, null, null
            ]);

            var cacheUpdatable = Activator.CreateInstance(
                typeof(DbSetCacheUpdateableWithIncludes<>).MakeGenericType(propRealType),
                [
                    DvlSql, DvlSqlCache, NameProvider, nextIncludes, Options, DtoMapper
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
                        System.Exts.Extensions.ConvertToConcreteList(removeRangeObjects, propRealType), cacheRemovable,
                        null
                    ]) as IAddRemoveExecutable)!;

            if (addRangeObjects.Count > 0)
                yield return (Activator.CreateInstance(
                    typeof(AddRangeExecutor<>).MakeGenericType(propRealType),
                    [
                        System.Exts.Extensions.ConvertToConcreteList(addRangeObjects, propRealType), cacheAddable,
                        addAfterAction
                    ]) as IAddRemoveExecutable)!;

            if (updateRangeNewObjects.Count > 0 || updateRangeOldObjects.Count > 0)
                yield return (Activator.CreateInstance(
                        typeof(UpdateRangeExecutor<>).MakeGenericType(propRealType),
                        [
                            System.Exts.Extensions.ConvertToConcreteList(updateRangeNewObjects, propRealType),
                            System.Exts.Extensions.ConvertToConcreteList(updateRangeOldObjects, propRealType),
                            cacheUpdatable
                        ]) as //updateAfterAction
                    IAddRemoveExecutable)!;
        }
    }

    protected IEnumerable<IAddRemoveExecutable> GetExecutableIncludes(T newValue, T oldValue,
        List<Include> includes) =>
        GetExecutableIncludes([newValue], [oldValue], includes);
}