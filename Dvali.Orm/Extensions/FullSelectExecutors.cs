// using System.Data;
// using System.Exts;
// using System.Reflection;

using System.Data;
using DvlSql.Expressions;

// using static DvlSql.ExpressionHelpers;

namespace Dvali.Orm.Extensions;

internal static class FullSelectExecutors
{
    public static void AddExecutionWhere(this IFullSelectExpressionBuilder builder, DvlSqlBinaryExpression binaryExpression)
    {
        ArgumentNullException.ThrowIfNull(binaryExpression);
        var existing = builder.GetFullSelect().Where?.InnerExpression;
        builder.AddWhere(existing is null ? binaryExpression : existing & binaryExpression);
    }

    public static async Task<TResult> ExecuteAsync<TResult>(this DvlSqlFullSelectExpression select, IDvlSql dvlSql,
        Func<ISelectExecutable, Task<TResult>> executer) =>
        await executer(@select.GetExecutable(dvlSql));

    public static async Task<bool> AnyAsync(this DvlSqlFullSelectExpression select, IDvlSql dvlSql,
        int? timeout, CancellationToken token)
    {
        if (select.Skip is null)
            return await select.ExecuteAsync(dvlSql, exec => exec.AnyAsync(timeout, token));

        // exec.AnyAsync adds TOP, which SQL Server doesn't allow together with OFFSET
        var rows = await select.GetExecutable(dvlSql, fetchNextRows: 1)
            .ToListAsync(static _ => true, timeout, CommandBehavior.Default, token);
        return rows.Count != 0;
    }

    public static Task<bool> AnyAsync(this DvlSqlFullSelectExpression select, IDvlSql dvlSql,
        DvlSqlBinaryExpression binaryExpression, int? timeout, CancellationToken token)
    {
        ArgumentNullException.ThrowIfNull(binaryExpression);
        if (select.Skip is not null || select.Select.Top is not null)
            throw new InvalidOperationException("AnyAsync/AllAsync with a predicate can't be used after Skip or Take.");

        return select.ExecuteAsync(dvlSql, exec => exec.AnyAsync(binaryExpression, timeout, token));
    }

    public static async Task<bool> AllAsync(this DvlSqlFullSelectExpression select, IDvlSql dvlSql,
        DvlSqlBinaryExpression binaryExpression, int? timeout, CancellationToken token)
    {
        ArgumentNullException.ThrowIfNull(binaryExpression);

        // ! negates the predicate in place, so it has to be negated back for the caller
        var negated = !binaryExpression;
        try
        {
            return !await select.AnyAsync(dvlSql, negated, timeout, token);
        }
        finally
        {
            _ = !negated;
        }
    }

    public static ISelectExecutable GetExecutable(this DvlSqlFullSelectExpression select, IDvlSql dvlSql,
        int? fetchNextRows = null)
    {
        var selector = select.From switch
        {
            DvlSqlFullSelectExpression selectExp => dvlSql.From(selectExp),
            DvlSqlFromWithTableExpression fromWithTable => dvlSql.From(fromWithTable),
            _ => throw new NotImplementedException("From not implemented")
        };

        if (select.Join?.Count != 0)
            foreach (var join in select.Join!)
                selector = join switch
                {
                    DvlSqlJoinExpression<int> intJoin => ConcreteJoin(selector, intJoin),
                    DvlSqlJoinExpression<Guid> guidJoin => ConcreteJoin(selector, guidJoin),
                    DvlSqlJoinExpression<string> stringJoin => ConcreteJoin(selector, stringJoin),
                    DvlSqlJoinExpression<long> longJoin => ConcreteJoin(selector, longJoin),
                    _ => throw new NotImplementedException($"Join '{join.GetType().Name}' is not implemented")
                };

        ISelectable selectable = selector;

        if (select.Where is not null)
        {
            var filter = selector.Where(select.Where.InnerExpression, select.Where.Parameters);

            if (select.GroupBy is not null)
            {
                var grouper = filter.GroupBy([.. select.GroupBy.ParameterNames]);
                if (select.GroupBy.BinaryExpression is not null)
                    grouper.Having(select.GroupBy.BinaryExpression);

                selectable = grouper;
            }
            else selectable = filter;
        }
        else if (select.GroupBy is not null)
        {
            var grouper = selector.GroupBy([.. select.GroupBy.ParameterNames]);
            if (select.GroupBy.BinaryExpression is not null)
                grouper.Having(select.GroupBy.BinaryExpression);

            selectable = grouper;
        }

        IOrderExecutable orderer = select.Select.Top is not null
            ? selectable.SelectTop((int)select.Select.Top, [.. select.Select.ParameterNames])
            : selectable.Select([.. select.Select.ParameterNames]);

        if (select.OrderBy is not null)
            foreach (var param in select.OrderBy.Params)
            {
                orderer = param switch
                {
                    { ordering: Ordering.ASC } => orderer.OrderBy(param.column),
                    { ordering: Ordering.DESC } => orderer.OrderByDescending(param.column),
                    _ => throw new NotImplementedException("Ordering Not Implemented")
                };
            }

        ISelectExecutable selectExecutable = orderer;
        if (select.Skip is not null)
            selectExecutable = orderer.Skip(select.Skip.OffsetRows, fetchNextRows ?? select.Skip.FetchNextRows);

        return selectExecutable;

        static ISelector ConcreteJoin<T>(ISelector selector, DvlSqlJoinExpression<T> join)
            =>
                join switch
                {
                    DvlSqlInnerJoinExpression<T> => selector.Join(join.TableName, join.ComparisonExpression),
                    DvlSqlLeftJoinExpression<T> => selector.LeftJoin(join.TableName, join.ComparisonExpression),
                    DvlSqlRightJoinExpression<T> => selector.RightJoin(join.TableName, join.ComparisonExpression),
                    _ => throw new NotImplementedException("Join type is not implemented")
                };
    }

    // public static async Task ExecuteAsync<T>(
    //     this IList<(DvlSqlFullSelectExpression @select, List<PropertyInfo> props)> fullSelectWithTypes, 
    //     T instance, IDvlSql dvlSql, Dictionary<PropertyInfo, string> propertyNames,
    //     int? timeout = null, CommandBehavior behavior = CommandBehavior.Default, CancellationToken token = default)
    // {
    //     if (fullSelectWithTypes.Count == 0)
    //         return;
    //     var primaryKey = GetPrimaryKey<T>();
    //     var primaryKeyProperty = typeof(T).GetProperty(primaryKey) ??
    //                              throw new Exception($"PrimaryKey was not found in {typeof(T).Name}");
    //     var sourceId =  ConstantExp(primaryKeyProperty.GetValue(instance));
    //
    //     var alreadySettedProperties = new HashSet<(PropertyInfo, object?)>();
    //
    //     foreach (var (select, properties) in fullSelectWithTypes)
    //     {
    //         var table = (select.From as DvlSqlFromWithTableExpression)?.TableName ?? throw new NotImplementedException("From should be table");
    //         var parameterName = table[(table.IndexOf("AS", StringComparison.Ordinal) + 3)..];
    //         parameterName = string.IsNullOrEmpty(parameterName) ? table : parameterName;
    //         if (select.Where is null)
    //             select.Where = WhereExp(ConstantExp($"{parameterName}.{primaryKey}", true) == sourceId);
    //         else select.Where.Add(ConstantExp($"{parameterName}.{primaryKey}", true) == sourceId);
    //         @select.OrderBy ??= OrderByExp(($"{parameterName}.{primaryKey}", Ordering.ASC));
    //         var result = await select.ExecuteAsync(dvlSql,
    //             exec => exec.ToListAsync(
    //                 DataReaders.GetReaderFuncForObject<T>(propertyNames, [.. properties]), timeout, behavior,
    //                 token));
    //
    //         SetProperty(instance, result,
    //             alreadySettedProperties, properties, 0);
    //     }
    // }
    //
    // public static async Task ExecuteAsync<T>(
    //     this IList<(DvlSqlFullSelectExpression @select, List<PropertyInfo> props)> fullSelectWithTypes, List<T> list,
    //     IDvlSql dvlSql, Dictionary<PropertyInfo, string> parameterNames,
    //     int? timeout = null,
    //     CommandBehavior behavior = CommandBehavior.Default, CancellationToken token = default)
    // {
    //     if (fullSelectWithTypes.Count == 0)
    //         return;
    //
    //     var primaryKey = GetPrimaryKey<T>();
    //     var primaryKeyProperty = typeof(T).GetProperty(primaryKey) ??
    //                              throw new Exception($"PrimaryKey was not found in {typeof(T).Name}");
    //     var sourceIds = list.Select(s => ConstantExp(primaryKeyProperty.GetValue(s))).ToArray();
    //
    //     var alreadySettedProperties = new HashSet<(PropertyInfo, object?)>();
    //
    //     foreach (var (select, properties) in fullSelectWithTypes)
    //     {
    //         var table = (select.From as DvlSqlFromWithTableExpression)?.TableName
    //                     ?? throw new NotImplementedException("From should be table");
    //         var parameterName = table[(table.IndexOf("AS", StringComparison.Ordinal) + 3)..];
    //         parameterName = string.IsNullOrEmpty(parameterName) ? table : parameterName;
    //         if (select.Where is null)
    //             select.Where = WhereExp(InExp($"{parameterName}.{primaryKey}", sourceIds));
    //         else select.Where.Add(InExp($"{parameterName}.{primaryKey}", sourceIds));
    //         @select.OrderBy ??= OrderByExp(($"{parameterName}.{primaryKey}", Ordering.ASC));
    //
    //         var result = await select.ExecuteAsync(dvlSql,
    //             exec => exec.ToListAsync(DataReaders.GetReaderFuncForObject<T>(parameterNames, [.. properties]), timeout, behavior, token));
    //
    //         var objListWithoutDuplicates = result?
    //             .Where(res => res != null)
    //             .GroupBy(res => primaryKeyProperty.GetValue(res)!)
    //             .ToDictionary(gr => gr.Key, gr => gr.Select(g => (object)g!)
    //             .ToList());
    //
    //         if (objListWithoutDuplicates?.Count > 0)
    //             foreach (var instance in list)
    //             {
    //                 var primaryKeyValue = primaryKeyProperty.GetValue(instance);
    //                 if (primaryKeyValue != null &&
    //                     objListWithoutDuplicates.TryGetValue(primaryKeyValue, out List<object>? value))
    //                     SetProperty(instance!, value, alreadySettedProperties, properties, 0);
    //             }
    //     }

    // }
    //
    // public static void SetProperty<T>(T @obj,
    //     List<T> objList,
    //     HashSet<(PropertyInfo, object?)> alreadySettedProperties,
    //     List<PropertyInfo> properties, int index)
    // {
    //     Type GetRealType(PropertyInfo prop) => prop.IsGenericType(typeof(ICollection<>))
    //         ? prop.PropertyType.GetGenericArguments()[0]
    //         : prop.PropertyType;
    //
    //     if (index >= properties.Count)
    //         return;
    //     if (objList.Count == 0)
    //         return;
    //
    //     var propToSet = properties[index];
    //     if (propToSet == null)
    //         return;
    //     var curType = GetRealType(propToSet);
    //
    //     var primaryKey = GetPrimaryKey(curType);
    //     var primaryKeyProperty = curType.GetProperty(primaryKey) ?? throw new Exception("PrimaryKey was not found");
    //
    //     var objListWithoutDuplicates = propToSet.IsGenericType(typeof(ICollection<>))
    //         ? objList.SelectMany(o =>
    //                 propToSet.GetValue(o) is ICollection<object> col ? col : [])
    //                 .Where(o => primaryKeyProperty.GetValue(o) != null)
    //                 .GroupBy(o => primaryKeyProperty.GetValue(o)!)
    //                 .ToDictionary(gr => gr.Key, gr => gr.ToList())
    //         : objList.Select(o => propToSet.GetValue(o)!)//Nullable values are filtered in next statement
    //                 .Where(o => o != null && primaryKeyProperty.GetValue(o) != null)
    //                 .GroupBy(o => primaryKeyProperty.GetValue(o)!)
    //                 .ToDictionary(gr => gr.Key, gr => gr.ToList());
    //
    //     if (objListWithoutDuplicates.Count == 0)
    //         return;
    //
    //     if (alreadySettedProperties.Contains((propToSet, obj)))
    //     {
    //         //already exists property
    //         var existedPropValue = propToSet.GetValue(obj);
    //         if (existedPropValue is ICollection<object> collection)
    //         {
    //             foreach (var obj1 in collection)
    //             {
    //                 var primaryKeyVal = primaryKeyProperty.GetValue(obj1);
    //                 if (primaryKeyVal != null && 
    //                     objListWithoutDuplicates.TryGetValue(primaryKeyVal, out List<object>? value))
    //                     SetProperty(obj1, value, alreadySettedProperties,
    //                         properties, index + 1);
    //             }
    //         }
    //         else
    //             SetNextProperty(obj!);
    //
    //         return;
    //     }
    //
    //     if (!propToSet.IsGenericType(typeof(ICollection<>)))
    //     {
    //         var val = objListWithoutDuplicates.First().Value.FirstOrDefault();
    //         if (val != null)
    //             propToSet.SetValue(obj, val);
    //
    //         var nextObjList = objListWithoutDuplicates.SelectMany(keyValue => keyValue.Value).ToList();
    //         SetProperty(val, nextObjList!, alreadySettedProperties, properties, index + 1);
    //     }
    //     else
    //     {
    //         var array = Array.CreateInstance(curType, objListWithoutDuplicates.Count);
    //         int i = 0;
    //         foreach (var keyValuePair in objListWithoutDuplicates)
    //         {
    //             var objInstance = keyValuePair.Value.First();
    //             SetProperty(objInstance, keyValuePair.Value, alreadySettedProperties, properties, index + 1);
    //             array.SetValue(objInstance, i++);
    //         }
    //
    //         propToSet.SetValue(obj, array);
    //     }
    //
    //     alreadySettedProperties.Add((propToSet, obj));
    //
    //     void SetNextProperty(object obj1) //Dictionary<object, List<object>> objListWithoutDuplicates)
    //     {
    //         var nextObjList = objListWithoutDuplicates.SelectMany(keyValue => keyValue.Value).ToList();
    //         SetProperty(obj1, nextObjList, alreadySettedProperties, properties, index + 1);
    //     }
    // }
}