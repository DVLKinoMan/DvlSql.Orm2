using System.Collections;
using System.Data;
using System.Exts;
using System.Reflection;
using DvlSql.Orm.Implementation;
using static DvlSql.Orm.Extensions.DataReaders;
using static DvlSql.ExpressionHelpers;

namespace DvlSql.Orm.Extensions;

internal static class IncludeHelpers
{
    /// <summary>
    /// Sets collections for instance from collectionIncludes
    /// </summary>
    /// <param name="secondaryIncludes"></param>
    /// <param name="instance"></param>
    /// <param name="dvlSql"></param>
    /// <param name="timeout"></param>
    /// <param name="token"></param>
    /// <typeparam name="T"></typeparam>
    public static async Task SetSecondaryIncludeResults<T>(this IEnumerable<Include> secondaryIncludes, T instance,
        IDvlSql dvlSql, int? timeout = null,
        CancellationToken token = default) =>
        await SetSecondaryIncludeResults(secondaryIncludes, [instance], dvlSql, timeout, token);

    /// <summary>
    /// Sets collections for instances from collectionIncludes
    /// </summary>
    /// <param name="secondaryIncludes"></param>
    /// <param name="instances"></param>
    /// <param name="dvlSql"></param>
    /// <param name="timeout"></param>
    /// <param name="token"></param>
    /// <typeparam name="T"></typeparam>
    /// <exception cref="InvalidOperationException"></exception>
    public static async Task SetSecondaryIncludeResults<T>(this IEnumerable<Include> secondaryIncludes,
        List<T?> instances,
        IDvlSql dvlSql, int? timeout = null,
        CancellationToken token = default)
    {
        if (typeof(T).IsTuple())
        {
            foreach (var includes in secondaryIncludes.GroupBy(g => g.Depth)
                         .OrderBy(g => g.Key)
                         .Select(g => g.ToList()))
            foreach (var tupleInstances in TupleHelpers.GetInstancesFromTuple(instances, typeof(DvlSqlEntityBase)))
                await Execute(includes, tupleInstances);

            return;
        }

        foreach (var includes in secondaryIncludes
                     .GroupBy(g => g.Depth)
                     .OrderBy(g => g.Key)
                     .Select(g => g.ToList()))
            await Execute(includes, instances.Select(i => (object)i!).ToList());

        return;

        async Task Execute(List<Include> includes, List<object> actualInstances)
        {
            foreach (var include in includes)
            {
                var includeInstances = include.GetInstancesOfInclude(actualInstances);
                if (includeInstances.Count == 0)
                    continue;

                var type = includeInstances[0].GetType().GetRealType();
                var (type1Prop, type2Prop) =
                    EntityRelationshipHelper.GetRelationshipProperties(type, include.Entity.Type);

                var instancesDict = includeInstances.ToDictionaryList(i => type1Prop.GetValue(i)!.ToString()!);

                await BuildSelectAndExecute(
                    instancesDict.Select(inst => inst.Key),
                    include,
                    type2Prop,
                    builder => builder.GetFullSelect().ExecuteAsync(dvlSql,
                        executable => executable.ToListAsync(
                            RecordReaderFunc(include.Entity.Type,
                                GetOrderedIncludedPropertiesForRecord(include).ToList()),
                            timeout,
                            CommandBehavior.Default, token)),
                    list => SetIncludePropertyToInstances(include, instancesDict, list, type2Prop));
            }
        }

        static async Task BuildSelectAndExecute(
            IEnumerable<string> instancesPrimaryKeys,
            Include include,
            PropertyInfo type2Prop,
            Func<IFullSelectExpressionBuilder, Task<List<object?>>> executeFuncAsync,
            Action<List<object?>> afterExecute)
        {
            var builder = include.FullSelectExpressionBuilder ??
                          throw new InvalidOperationException("FullSelectExpressionBuilder should not be null");
            var nameProvider = include.NameProvider ??
                               throw new InvalidOperationException("NameProvider should not be null");

            builder.AddAliasToFrom(AsExp(nameProvider.GetName(include.Entity)));
            builder.AddSelect(include);
            builder.AddWhere(
                InExp(nameProvider.GetName(include.Entity, type2Prop),
                    instancesPrimaryKeys.Select(ExpressionHelpers.GetConstantExp).ToArray()));

            var list = await executeFuncAsync(builder);

            afterExecute(list);
        }

        static void SetIncludePropertyToInstances(Include include, Dictionary<string, List<object>> instancesDict,
            List<object?> result,
            PropertyInfo type2Prop)
        {
            foreach (var gr in result.GroupBy(g => type2Prop.GetValue(g)!.ToString()!))
            {
                if (include.PropertyInfo.PropertyType.IsIEnumerable())
                {
                    var concreteList = gr.ConvertToConcreteList(include.Entity.Type);
                    foreach (var inst in instancesDict[gr.Key])
                        include.PropertyInfo.SetValue(inst, concreteList);
                }
                else
                {
                    var concreteObject = gr.ConvertToConcreteObject(include.Entity.Type);
                    foreach (var inst in instancesDict[gr.Key])
                        include.PropertyInfo.SetValue(inst, concreteObject);
                }
            }
        }
    }

    /// <summary>
    /// Sets collections for instance from collectionIncludes
    /// </summary>
    /// <param name="secondaryIncludes"></param>
    /// <param name="instance"></param>
    /// <param name="dvlSql"></param>
    /// <param name="dtoMapper"></param>
    /// <param name="timeout"></param>
    /// <param name="token"></param>
    /// <typeparam name="T"></typeparam>
    /// <typeparam name="TDto"></typeparam>
    public static async Task SetSecondaryIncludeResultsForDto<TDto, T>(this IEnumerable<Include> secondaryIncludes,
        TDto instance,
        IDvlSql dvlSql,
        IDtoMapper dtoMapper,
        int? timeout = null,
        CancellationToken token = default)
        where TDto : DvlDtoBase<T>
        where T : DvlSqlEntityBase =>
        await SetSecondaryIncludeResultsForDto<TDto, T>(secondaryIncludes, [instance], dvlSql, dtoMapper, timeout,
            token);

    /// <summary>
    /// Sets collections for instances from collectionIncludes for dtos
    /// </summary>
    /// <param name="secondaryIncludes"></param>
    /// <param name="instances"></param>
    /// <param name="dvlSql"></param>
    /// <param name="dtoMapper"></param>
    /// <param name="timeout"></param>
    /// <param name="token"></param>
    /// <typeparam name="T"></typeparam>
    /// <typeparam name="TDto"></typeparam>
    /// <exception cref="InvalidOperationException"></exception>
    public static async Task SetSecondaryIncludeResultsForDto<TDto, T>(this IEnumerable<Include> secondaryIncludes,
        List<TDto?> instances,
        IDvlSql dvlSql,
        IDtoMapper dtoMapper,
        int? timeout = null,
        CancellationToken token = default)
        where TDto : DvlDtoBase<T>
        where T : DvlSqlEntityBase
    {
        foreach (var includes in secondaryIncludes
                     .GroupBy(g => g.Depth)
                     .OrderBy(g => g.Key)
                     .Select(g => g.ToList()))
            await Execute(includes, instances.Select(i => (object)i!).ToList());

        return;

        async Task Execute(List<Include> includes, List<object> actualInstances)
        {
            foreach (var include in includes)
            {
                var includeInstances = include.GetInstancesOfIncludeForDto(actualInstances, dtoMapper);
                if (includeInstances.Count == 0)
                    continue;

                var dtoType = includeInstances[0].GetType().GetRealType();
                var entityType = dtoType.GetEntityTypeForDto()
                                 ?? throw new InvalidOperationException(
                                     $"Type: {dtoType} is not derived from DvlDtoBase class");
                var (type1Prop, type2Prop) =
                    EntityRelationshipHelper.GetRelationshipProperties(entityType, include.Entity.Type);

                var type1DtoProp = dtoMapper.GetDtoPropertyForEntityProperty(dtoType, type1Prop)
                                   ?? throw new InvalidOperationException(
                                       $"Could not find Entity Property: {type1Prop.Name} in Dto Type: {dtoType}");

                var instancesDict = includeInstances.ToDictionaryList(i => type1DtoProp.GetValue(i)!.ToString()!);

                var dtoProperty = dtoMapper.GetDtoPropertyForEntityProperty(dtoType, include.PropertyInfo)
                                  ?? throw new InvalidOperationException("Property was not found in dto");
                var dtoPropertyRealType = dtoProperty.GetRealType();

                await BuildSelectAndExecute(
                    dtoPropertyRealType,
                    instancesDict.Select(inst => inst.Key),
                    include,
                    type2Prop,
                    builder => builder.GetFullSelect().ExecuteAsync(dvlSql,
                        executable => executable.ToListAsync(
                            RecordReaderFunc(dtoPropertyRealType,
                                GetOrderedIncludedPropertiesForDtoRecord(dtoType, dtoMapper, include).ToList()),
                            timeout,
                            CommandBehavior.Default, token)),
                    list => SetIncludePropertyToInstances(dtoProperty, dtoPropertyRealType, instancesDict, list,
                        type2Prop));
            }
        }

        static async Task BuildSelectAndExecute(
            Type dtoPropRealType,
            IEnumerable<string> instancesPrimaryKeys,
            Include include,
            PropertyInfo type2Prop,
            Func<IFullSelectExpressionBuilder, Task<List<object?>>> executeFuncAsync,
            Action<List<object?>> afterExecute)
        {
            var builder = include.FullSelectExpressionBuilder ??
                          throw new InvalidOperationException("FullSelectExpressionBuilder should not be null");
            var nameProvider = include.NameProvider ??
                               throw new InvalidOperationException("NameProvider should not be null");

            builder.AddAliasToFrom(AsExp(nameProvider.GetName(include.Entity)));
            builder.AddSelectForDto(dtoPropRealType, include);
            builder.AddWhere(
                InExp(nameProvider.GetName(include.Entity, type2Prop),
                    instancesPrimaryKeys.Select(ExpressionHelpers.GetConstantExp).ToArray()));

            var list = await executeFuncAsync(builder);

            afterExecute(list);
        }

        void SetIncludePropertyToInstances(PropertyInfo dtoProperty, Type dtoPropRealType,
            Dictionary<string, List<object>> instancesDict,
            List<object?> result,
            PropertyInfo type2Prop)
        {
            var dtoType2Prop = dtoMapper.GetDtoPropertyForEntityProperty(dtoPropRealType, type2Prop)
                               ?? throw new InvalidOperationException("Property was not found in dto");

            foreach (var gr in result.GroupBy(g => dtoType2Prop.GetValue(g)!.ToString()!))
            {
                if (dtoProperty.PropertyType.IsIEnumerable())
                {
                    var concreteList = gr.ConvertToConcreteList(dtoPropRealType);
                    foreach (var inst in instancesDict[gr.Key])
                        dtoProperty.SetValue(inst, concreteList);
                }
                else
                {
                    var concreteObject = gr.ConvertToConcreteObject(dtoPropRealType);
                    foreach (var inst in instancesDict[gr.Key])
                        dtoProperty.SetValue(inst, concreteObject);
                }
            }
        }
    }

    public static IEnumerable<PropertyInfo> GetOrderedIncludedPropertiesForRecord(params Include[] includes)
    {
        foreach (var include in includes)
        {
            //tocheck maybe this will not work in future
            if (!include.IsRoot || include.Depth == 0)
                yield return include.PropertyInfo;
            foreach (var nextInclude in include.NextIncludes.Where(inc => !inc.IsRoot))
            foreach (var prop in GetOrderedIncludedPropertiesForRecord(nextInclude))
                yield return prop;
        }
    }

    public static IEnumerable<PropertyInfo> GetOrderedIncludedPropertiesForDtoRecord(Type dtoType, IDtoMapper mapper,
        params Include[] includes)
    {
        foreach (var include in includes)
        {
            var dtoProp = mapper.GetDtoPropertyForEntityProperty(dtoType, include.PropertyInfo);
            //tocheck maybe this will not work in future
            if (!include.IsRoot || include.Depth == 0)
                yield return dtoProp;
            foreach (var nextInclude in include.NextIncludes.Where(inc => !inc.IsRoot))
            foreach (var prop in GetOrderedIncludedPropertiesForDtoRecord(dtoProp.GetRealType(), mapper, nextInclude))
                yield return prop;
        }
    }

    /// <summary>
    /// Gets all the instances in the path of include
    /// </summary>
    /// <param name="include"></param>
    /// <param name="instances"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    private static List<object> GetInstancesOfInclude<T>(this Include include, List<T> instances)
    {
        var currObjects = instances.Select(i => (object)i!).ToList();
        return GetInstancesOfInclude(include, currObjects);
    }

    /// <summary>
    /// Gets all the instances in the path of include
    /// </summary>
    /// <param name="include"></param>
    /// <param name="instances"></param>
    /// <returns></returns>
    private static List<object> GetInstancesOfInclude(this Include include, List<object> instances)
    {
        var currObjects = instances.ToList();

        foreach (var prop in GetIncludePropertiesPath(include).Reverse())
        {
            List<object> currObjects2 = [];

            foreach (var currObject in currObjects)
            {
                if (currObject is IEnumerable enumerable)
                {
                    foreach (var obj in enumerable)
                    {
                        var propInstance = prop.GetValue(obj);
                        if (propInstance is not null)
                            currObjects2.Add(propInstance);
                    }
                }
                else
                {
                    var propInstance = prop.GetValue(currObject);
                    if (propInstance is not null)
                        currObjects2.Add(propInstance);
                }
            }

            currObjects = currObjects2;
        }

        return currObjects;
    }

    /// <summary>
    /// Gets all the instances in the path of include for dto
    /// </summary>
    /// <param name="include"></param>
    /// <param name="dtoInstances"></param>
    /// <param name="dtoMapper"></param>
    /// <returns></returns>
    private static List<object> GetInstancesOfIncludeForDto(this Include include, List<object> dtoInstances,
        IDtoMapper dtoMapper)
    {
        var currObjects = dtoInstances.ToList();

        if (currObjects.Count == 0)
            return currObjects;

        foreach (var prop in GetIncludePropertiesPath(include).Reverse())
        {
            List<object> currObjects2 = [];

            if (currObjects.Count == 0)
                break;

            var dtoProp = dtoMapper.GetDtoPropertyForEntityProperty(currObjects[0].GetType().GetRealType(), prop);

            if (dtoProp is null)
                break;

            foreach (var currObject in currObjects)
            {
                if (currObject is IEnumerable enumerable)
                {
                    foreach (var obj in enumerable)
                    {
                        var propInstance = dtoProp.GetValue(obj);
                        if (propInstance is not null)
                            currObjects2.Add(propInstance);
                    }
                }
                else
                {
                    var propInstance = dtoProp.GetValue(currObject);
                    if (propInstance is not null)
                        currObjects2.Add(propInstance);
                }
            }

            currObjects = currObjects2;
        }

        return currObjects;
    }

    public static IEnumerable<PropertyInfo> GetIncludePropertiesPath(this Include include)
    {
        var currInc = include.PreviousInclude;
        while (currInc != null)
        {
            yield return currInc.PropertyInfo;
            currInc = currInc.PreviousInclude;
        }
    }

    public static IEnumerable<Include> GetEntityIncludes<TResult>(this IEnumerable<Include> includes) =>
        !typeof(DvlSqlEntityBase).IsAssignableFrom(typeof(TResult))
            ? []
            : includes.Where(v => typeof(TResult).ContainsProperty(v.PropertyInfo));

    public static IEnumerable<Include> GetEntityIncludes(this IEnumerable<Include> includes, params Type[] types) =>
        types.Where(t => typeof(DvlSqlEntityBase).IsAssignableFrom(t))
            .SelectMany(t => includes.Where(v => t.ContainsProperty(v.PropertyInfo)));
}