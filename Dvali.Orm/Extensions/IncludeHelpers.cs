using System.Collections;
using System.Data;
using System.Exts;
using System.Reflection;
using Dvali.Orm.Implementation;
using static Dvali.Orm.Extensions.DataReaders;
using static DvlSql.ExpressionHelpers;

namespace Dvali.Orm.Extensions;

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

                var instancesDict = includeInstances.ToDictionaryList(i => type1Prop.GetValue(i)?.ToString());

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
                    instancesPrimaryKeys
                        .Select(key => ExpressionHelpers.GetKeyConstantExp(key, type2Prop.PropertyType)).ToArray()));

            var list = await executeFuncAsync(builder);

            afterExecute(list);
        }

        static void SetIncludePropertyToInstances(Include include, Dictionary<string, List<object>> instancesDict,
            List<object?> result,
            PropertyInfo type2Prop)
        {
            if (include.PropertyInfo.PropertyType.IsIEnumerable())
                foreach (var inst in instancesDict.Values.SelectMany(v => v).Distinct())
                    include.PropertyInfo.SetValue(inst, CreateEmptyCollection(include.PropertyInfo));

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
    /// <param name="cache"></param>
    /// <param name="timeout"></param>
    /// <param name="token"></param>
    /// <typeparam name="T"></typeparam>
    /// <typeparam name="TDto"></typeparam>
    public static async Task SetSecondaryIncludeResultsForDto<TDto, T>(this IEnumerable<Include> secondaryIncludes,
        TDto instance,
        IDvlSql dvlSql,
        IDvlSqlCache cache,
        int? timeout = null,
        CancellationToken token = default)
        where TDto : DvlQueryDtoBase<T>
        where T : DvlSqlEntityBase =>
        await SetSecondaryIncludeResultsForDto<TDto, T>(secondaryIncludes, [instance], dvlSql, cache, timeout,
            token);

    /// <summary>
    /// Sets collections for instances from collectionIncludes for dtos
    /// </summary>
    /// <param name="secondaryIncludes"></param>
    /// <param name="instances"></param>
    /// <param name="dvlSql"></param>
    /// <param name="cache"></param>
    /// <param name="timeout"></param>
    /// <param name="token"></param>
    /// <typeparam name="T"></typeparam>
    /// <typeparam name="TDto"></typeparam>
    /// <exception cref="InvalidOperationException"></exception>
    public static async Task SetSecondaryIncludeResultsForDto<TDto, T>(this IEnumerable<Include> secondaryIncludes,
        List<TDto?> instances,
        IDvlSql dvlSql,
        IDvlSqlCache cache,
        int? timeout = null,
        CancellationToken token = default)
        where TDto : DvlQueryDtoBase<T>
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
                var includeInstances = include.GetInstancesOfIncludeForDto(actualInstances, cache);
                if (includeInstances.Count == 0)
                    continue;

                var dtoType = includeInstances[0].GetType().GetRealType();
                var entityType = dtoType.GetEntityTypeForDto()
                                 ?? throw new InvalidOperationException(
                                     $"Type: {dtoType} is not derived from DvlDtoBase class");
                var (type1Prop, type2Prop) =
                    EntityRelationshipHelper.GetRelationshipProperties(entityType, include.Entity.Type);

                var type1DtoProp = cache.GetDtoProperty(dtoType, type1Prop);

                var instancesDict = includeInstances.ToDictionaryList(i => type1DtoProp.GetValue(i)?.ToString());

                if (instancesDict.Count == 0)
                    return;
                
                var dtoProperty = cache.GetDtoProperty(dtoType, include.PropertyInfo);
                var dtoPropertyRealType = dtoProperty.GetRealType();

                await BuildSelectAndExecute(
                    dtoPropertyRealType,
                    instancesDict.Select(inst => inst.Key),
                    include,
                    type2Prop,
                    builder => builder.GetFullSelect().ExecuteAsync(dvlSql,
                        executable => executable.ToListAsync(
                            RecordReaderFunc(dtoPropertyRealType,
                                GetOrderedIncludedPropertiesForDtoRecord(dtoType, cache, include).ToList()),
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
                    instancesPrimaryKeys
                        .Select(key => ExpressionHelpers.GetKeyConstantExp(key, type2Prop.PropertyType)).ToArray()));

            var list = await executeFuncAsync(builder);

            afterExecute(list);
        }

        void SetIncludePropertyToInstances(PropertyInfo dtoProperty, Type dtoPropRealType,
            Dictionary<string, List<object>> instancesDict,
            List<object?> result,
            PropertyInfo type2Prop)
        {
            var dtoType2Prop = cache.GetDtoProperty(dtoPropRealType, type2Prop);

            if (dtoProperty.PropertyType.IsIEnumerable())
                foreach (var inst in instancesDict.Values.SelectMany(v => v).Distinct())
                    dtoProperty.SetValue(inst, CreateEmptyCollection(dtoProperty));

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

    private static object CreateEmptyCollection(PropertyInfo propertyInfo)
    {
        var propertyType = propertyInfo.PropertyType;

        if (!propertyType.IsInterface && !propertyType.IsAbstract)
        {
            var instance = Activator.CreateInstance(propertyType);
            if (instance is IEnumerable)
                return instance;
        }

        var listType = typeof(List<>).MakeGenericType(propertyInfo.GetRealType());
        return Activator.CreateInstance(listType)
               ?? throw new InvalidOperationException($"Could not create an empty collection for {propertyType}");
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

    public static IEnumerable<PropertyInfo> GetOrderedIncludedPropertiesForDtoRecord(Type dtoType, IDvlSqlCache cache,
        params Include[] includes)
    {
        foreach (var include in includes)
        {
            var dtoProp = cache.GetDtoProperty(dtoType, include.PropertyInfo);
            //tocheck maybe this will not work in future
            if (!include.IsRoot || include.Depth == 0)
                yield return dtoProp;
            foreach (var nextInclude in include.NextIncludes.Where(inc => !inc.IsRoot))
            foreach (var prop in GetOrderedIncludedPropertiesForDtoRecord(dtoProp.GetRealType(), cache, nextInclude))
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
                if (currObject is IEnumerable enumerable and not string)
                {
                    foreach (var obj in enumerable)
                    {
                        if (obj is null) 
                            continue;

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
        
        var result = new List<object>();

        foreach (var item in currObjects)
        {
            if (item is IEnumerable enumerable and not string)
            {
                foreach (var inner in enumerable)
                {
                    if (inner is not null)
                        result.Add(inner);
                }
            }
            else
            {
                result.Add(item);
            }
        }
        
        return result;
    }

    /// <summary>
    /// Gets all the instances in the path of include for dto
    /// </summary>
    /// <param name="include"></param>
    /// <param name="dtoInstances"></param>
    /// <param name="cache"></param>
    /// <returns></returns>
    private static List<object> GetInstancesOfIncludeForDto(this Include include, List<object> dtoInstances,
        
        IDvlSqlCache cache)
    {
        var currObjects = dtoInstances.ToList();

        if (currObjects.Count == 0)
            return currObjects;

        foreach (var prop in GetIncludePropertiesPath(include).Reverse())
        {
            List<object> currObjects2 = [];

            if (currObjects.Count == 0)
                break;

            var dtoProp = cache.GetDtoProperty(currObjects[0].GetType().GetRealType(), prop);

            foreach (var currObject in currObjects)
            {
                if (currObject is IEnumerable enumerable and not string)
                {
                    foreach (var obj in enumerable)
                    {
                        if (obj is null) 
                            continue;
                        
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
        
        var result = new List<object>();

        foreach (var item in currObjects)
        {
            if (item is IEnumerable enumerable and not string)
            {
                foreach (var inner in enumerable)
                {
                    if (inner is not null)
                        result.Add(inner);
                }
            }
            else
            {
                result.Add(item);
            }
        }
        
        return result;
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