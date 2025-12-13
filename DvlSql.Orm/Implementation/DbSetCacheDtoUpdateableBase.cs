using System.Collections;
using System.Reflection;
using DvlSql.Orm.Extensions;

namespace DvlSql.Orm.Implementation;

internal class DbSetCacheDtoUpdateableBase<TDto, T>(
    IDvlSql dvlSql,
    IDvlSqlCache dvlSqlCache,
    INameProvider nameProvider,
    DvlSqlDbContextOptions options,
    IDtoMapper dtoMapper)
    where TDto : DvlDtoBase<T>
    where T : DvlSqlEntityBase
{
    protected readonly IDvlSql DvlSql = dvlSql;
    protected readonly IDvlSqlCache DvlSqlCache = dvlSqlCache;
    protected readonly INameProvider NameProvider = nameProvider;
    protected readonly DvlSqlDbContextOptions Options = options;
    protected readonly IDtoMapper DtoMapper = dtoMapper;
    private readonly Dictionary<TDto, DbSetCacheDtoUpdateableSettable<TDto, T>> _updateableSettablesDict = [];

    protected IEnumerable<IAddRemoveExecutable> GetExecutableIncludes(List<TDto> newValues, List<TDto> oldValues,
        List<Include> includes)
    {
        var primaryKeyProp = EntityRelationshipHelper.GetPrimaryKeyProperty<T>(Options.PrimaryKeyPattern);
        var dtoPrimaryKeyProp = DtoMapper.GetDtoPropertyForEntityProperty(typeof(TDto), primaryKeyProp)
                                ?? throw new InvalidOperationException(
                                    $"Couldn't find Primary Key Property in dto: {typeof(TDto).Name}");
        var (newValuesToAdd, newValuesToUpdate) = newValues
            .Select(n => (Key: dtoPrimaryKeyProp.GetValue(n), Value: n))
            .PartitionByPredicate(n => TypeHelpers.IsDefaultTypeValue(n.Key));
        var oldValuesDict = oldValues.ToDictionary(n => dtoPrimaryKeyProp.GetValue(n)!);

        if (newValuesToAdd.Count > 0)
        {
            var cacheAddable =
                new DbSetCacheAddable<T>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper, includes);
            yield return new AddDtoRangeExecutor<TDto, T>(newValuesToAdd.Select(v => v.Value), cacheAddable);
        }

        var dictIncludes = includes.ToDictionary(i => i.PropertyInfo);

        // This values foreign keys should not be updateable
        var foreignKeyUpdates =
            new HashSet<(PropertyInfo foreignKeyProp, PropertyInfo foreignKeyDtoProp, object key, TDto value)>();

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

        foreach (var dtoPrimProp in PropertyHelpers.PrimitiveProperties<TDto>())
            if (DtoMapper.TryGetEntityProperty<TDto, T>(dtoPrimProp, out var entityProp))
                foreach (var (key, newValue) in newValuesToUpdate)
                    if (!foreignKeyUpdates.Contains((entityProp, dtoPrimProp, key!, newValue)))
                        HandlePrimitive(entityProp, dtoPrimProp, key!, newValue);

        foreach (var (_, val) in _updateableSettablesDict)
            yield return val;

        _updateableSettablesDict.Clear();

        void HandlePrimitive(PropertyInfo entityProp, PropertyInfo dtoProp, object key, TDto newValue)
        {
            var propNewValue = dtoProp.GetValue(newValue);
            var oldValue = oldValuesDict.GetValueOrDefault(key);
            var propOldValue = dtoProp.GetValue(oldValue);
            if (TypeHelpers.AreNotEqual(propNewValue, propOldValue))
            {
                // var paramType = (propNewValue ?? propOldValue)!.GetType();
                // Calling set method with reflection
                ReflectionHelpers.CallGenericMethod(GetUpdateSettable(newValue),
                    nameof(DbSetCacheDtoUpdateableSettable<TDto, T>.Set),
                    m => m.GetParameters()[0].ParameterType == typeof(PropertyInfo), [entityProp.PropertyType],
                    entityProp,
                    propNewValue);
            }

            DbSetCacheDtoUpdateableSettable<TDto, T> GetUpdateSettable(TDto value)
            {
                _updateableSettablesDict.TryAdd(value,
                    new DbSetCacheDtoUpdateableSettable<TDto, T>(value, DvlSql, DvlSqlCache, NameProvider, Options,
                        DtoMapper));
                return _updateableSettablesDict[value];
            }
        }

        IEnumerable<IAddRemoveExecutable> HandleCollection(PropertyInfo prop)
        {
            var propRealType = PropertyHelpers.GetRealType(prop);
            var propPrimaryKeyProp =
                EntityRelationshipHelper.GetPrimaryKeyProperty(propRealType, Options.PrimaryKeyPattern);
            var nextIncludes = dictIncludes.TryGetValue(prop, out var include) ? include.NextIncludes : null;
            var dtoProp = DtoMapper.GetDtoPropertyForEntityProperty(typeof(TDto), prop)
                          ?? throw new InvalidOperationException(
                              $"Couldn't find Property: {prop.Name} in dto: {typeof(TDto).Name}");
            var dtoPropRealType = PropertyHelpers.GetRealType(dtoProp);
            var dtoPropPrimaryKeyProp = DtoMapper.GetDtoPropertyForEntityProperty(typeof(TDto), propPrimaryKeyProp)
                                        ?? throw new InvalidOperationException(
                                            $"Couldn't find Primary Key Property: {propPrimaryKeyProp.Name} in dto: {typeof(TDto).Name}");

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
                typeof(DbSetCacheUpdateableDtoWithIncludes<,>).MakeGenericType(dtoPropRealType, propRealType),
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
                var newPropValue = dtoProp.GetValue(newValue);
                var oldPropValue = dtoProp.GetValue(oldValue);

                if (newPropValue is null && oldPropValue is IEnumerable enumerableNotNullOldValue)
                {
                    if (prop.GetAttribute<RemoveCascadeAttribute>() is not null)
                        removeRangeObjects.AddRange(EnumerableHelpers.ConvertToIEnumerable(enumerableNotNullOldValue));
                }
                else if (oldPropValue is null && newPropValue is IEnumerable notNullNewValues)
                {
                    var enumerableObjList = EnumerableHelpers.ConvertToObjectList(notNullNewValues);
                    var (addValuesObjList, updateValuesObjList) = enumerableObjList.PartitionByPredicate(obj =>
                        TypeHelpers.IsDefaultTypeValue(dtoPropPrimaryKeyProp.GetValue(obj)));

                    var foreignKeyProp = EntityRelationshipHelper.GetForeignKeyProperty(propRealType, typeof(T),
                                             Options.ForeignKeyPattern, Options.ForeignKeyTypeReplacer) ??
                                         throw new InvalidOperationException("Foreign key property not found.");
                    var foreignKeyDtoProp = DtoMapper.GetDtoPropertyForEntityProperty(typeof(TDto), foreignKeyProp)
                                            ?? throw new InvalidOperationException(
                                                $"Couldn't find Property: {foreignKeyProp.Name} in dto: {typeof(TDto).Name}");
                    var primaryKeyValue = dtoPrimaryKeyProp.GetValue(newValue);

                    //Setting foreign keys for added values
                    foreach (var objValue in addValuesObjList)
                        foreignKeyDtoProp.SetValue(objValue, primaryKeyValue);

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
                    typeof(RemoveDtoRangeExecutor<,>).MakeGenericType(dtoPropRealType, propRealType),
                    [
                        EnumerableHelpers.ConvertToConcreteList(removeRangeObjects, dtoPropRealType), cacheRemovable,
                        removeAfterAction
                    ]) as IAddRemoveExecutable)!;

            if (addRangeObjects.Count > 0)
                yield return (Activator.CreateInstance(
                    typeof(AddDtoRangeExecutor<,>).MakeGenericType(dtoPropRealType, propRealType),
                    [
                        EnumerableHelpers.ConvertToConcreteList(addRangeObjects, dtoPropRealType), cacheAddable,
                        addAfterAction
                    ]) as IAddRemoveExecutable)!;

            if (updateRangeNewObjects.Count > 0 || updateRangeOldObjects.Count > 0)
            {
                var ctor = typeof(UpdateDtoRangeExecutor<,>).MakeGenericType(dtoPropRealType, propRealType)
                    .GetConstructors()[0];
                yield return (ctor.Invoke([
                        EnumerableHelpers.ConvertToConcreteList(updateRangeNewObjects, dtoPropRealType),
                        EnumerableHelpers.ConvertToConcreteList(updateRangeOldObjects, dtoPropRealType),
                        cacheUpdatable
                    ]) as //updateAfterAction
                    IAddRemoveExecutable)!;
            }
        }

        IEnumerable<IAddRemoveExecutable> HandleNotPrimitive(PropertyInfo prop)
        {
            //check if foreign key was changed and don't handle if yes

            var propRealType = PropertyHelpers.GetRealType(prop);
            var propPrimaryKeyProp =
                EntityRelationshipHelper.GetPrimaryKeyProperty(propRealType, Options.PrimaryKeyPattern);
            var nextIncludes = dictIncludes.TryGetValue(prop, out var include) ? include.NextIncludes : null;
            var dtoProp = DtoMapper.GetDtoPropertyForEntityProperty(typeof(TDto), prop)
                          ?? throw new InvalidOperationException(
                              $"Couldn't find Property: {prop.Name} in dto: {typeof(TDto).Name}");
            var dtoPropRealType = PropertyHelpers.GetRealType(dtoProp);
            var dtoPropPrimaryKeyProp = DtoMapper.GetDtoPropertyForEntityProperty(typeof(TDto), propPrimaryKeyProp)
                                        ?? throw new InvalidOperationException(
                                            $"Couldn't find Primary Key Property: {propPrimaryKeyProp.Name} in dto: {typeof(TDto).Name}");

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
                typeof(DbSetCacheUpdateableDtoWithIncludes<,>).MakeGenericType(dtoPropRealType, propRealType),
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
                var newPropValue = dtoProp.GetValue(newValue);
                var oldValue = oldValuesDict.GetValueOrDefault(key!);
                var oldPropValue = dtoProp.GetValue(oldValue);

                if (newPropValue is null && oldPropValue is { } notNullOldValue)
                {
                    //update in current entity
                    var foreignKeyProp = EntityRelationshipHelper.GetForeignKeyProperty(typeof(T), propRealType,
                                             Options.ForeignKeyPattern,
                                             Options.ForeignKeyTypeReplacer) ??
                                         throw new InvalidOperationException("Foreign key property not found.");
                    var foreignKeyDtoProp = DtoMapper.GetDtoPropertyForEntityProperty(typeof(TDto), foreignKeyProp)
                                            ?? throw new InvalidOperationException(
                                                $"Couldn't find Foreign Key Property {foreignKeyProp.Name} in dto: {typeof(TDto).Name}");

                    foreignKeyDtoProp.SetValue(newValue, null);

                    if (prop.GetAttribute<RemoveCascadeAttribute>() is not null)
                    {
                        removeRangeObjects.Add(notNullOldValue);
                        foreignKeyUpdates.Add((foreignKeyProp, foreignKeyDtoProp, key!, newValue));
                    }
                }
                else if (newPropValue is { } notNullNewValue &&
                         dtoPropPrimaryKeyProp.GetValue(notNullNewValue) is { } propPrimaryKeyValue &&
                         TypeHelpers.IsDefaultTypeValue(propPrimaryKeyValue))
                {
                    int indexInAddedValues = addRangeObjects.Count;
                    addRangeObjects.Add(notNullNewValue);

                    //Action for updating current dto foreign key after insertion
                    addAfterAction += primaryKeyValues =>
                    {
                        var foreignKeyProp = EntityRelationshipHelper.GetForeignKeyProperty(typeof(T), propRealType,
                                                 Options.ForeignKeyPattern,
                                                 Options.ForeignKeyTypeReplacer) ??
                                             throw new InvalidOperationException("Foreign key property not found.");
                        var foreignKeyDtoProp = DtoMapper.GetDtoPropertyForEntityProperty(typeof(TDto), foreignKeyProp)
                                                ?? throw new InvalidOperationException(
                                                    $"Couldn't find Foreign Key Property: {foreignKeyProp.Name} in dto: {typeof(TDto).Name}");
                        foreignKeyDtoProp.SetValue(newValue, primaryKeyValues[indexInAddedValues]);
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
                foreach (var (foreignKeyProp, foreignKeyDtoProp, key, value) in foreignKeyUpdates)
                    HandlePrimitive(foreignKeyProp, foreignKeyDtoProp, key, value);

                foreach (var (_, val) in _updateableSettablesDict)
                    yield return val;

                _updateableSettablesDict.Clear();
            }

            if (removeRangeObjects.Count > 0)
                yield return (Activator.CreateInstance(
                    typeof(RemoveDtoRangeExecutor<,>).MakeGenericType(dtoPropRealType, propRealType),
                    [
                        EnumerableHelpers.ConvertToConcreteList(removeRangeObjects, dtoPropRealType), cacheRemovable,
                        null
                    ]) as IAddRemoveExecutable)!;

            if (addRangeObjects.Count > 0)
                yield return (Activator.CreateInstance(
                    typeof(AddDtoRangeExecutor<,>).MakeGenericType(dtoPropRealType, propRealType),
                    [
                        EnumerableHelpers.ConvertToConcreteList(addRangeObjects, dtoPropRealType), cacheAddable,
                        addAfterAction
                    ]) as IAddRemoveExecutable)!;

            if (updateRangeNewObjects.Count > 0 || updateRangeOldObjects.Count > 0)
                yield return (Activator.CreateInstance(
                        typeof(UpdateDtoRangeExecutor<,>).MakeGenericType(dtoPropRealType, propRealType),
                        [
                            EnumerableHelpers.ConvertToConcreteList(updateRangeNewObjects, dtoPropRealType),
                            EnumerableHelpers.ConvertToConcreteList(updateRangeOldObjects, dtoPropRealType),
                            cacheUpdatable
                        ]) as //updateAfterAction
                    IAddRemoveExecutable)!;
        }
    }
}