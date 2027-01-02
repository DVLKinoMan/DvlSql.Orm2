using System.Data;
using System.Exts;
using System.Reflection;

namespace Dvali.Orm.Extensions;

public static class DataReaders
{
    /// <summary>
    /// Gets function which can read record
    /// </summary>
    /// <param name="includingProperties">Sequential properties of concrete type which can be set (Order is important)</param>
    /// <typeparam name="TResult"></typeparam>
    /// <returns></returns>
    public static Func<IDataReader, TResult?>
        RecordReaderFunc<TResult>(List<PropertyInfo>? includingProperties = null) =>
        reader =>
        {
            if (typeof(TResult).IsRecord())
                return reader.GetRecordInstance<TResult>();

            if (typeof(TResult).IsTuple())
                return reader.GetTupleInstance<TResult>(includingProperties);

            if ((typeof(TResult).IsCustomClass()
                 && System.Exts.Extensions.HasParameterlessConstructor<TResult>())
                || typeof(TResult).IsCustomStruct()) //is struct or class 
                return reader.GetObjectInstance<TResult>(includingProperties).Instance;

            return reader.FieldCount > 0
                   && reader[0] != DBNull.Value
                ? (TResult?)reader[0]
                : default;
        };

    public static Func<IDataReader, object?>
        RecordReaderFunc(Type type, List<PropertyInfo>? includingProperties = null) =>
        reader => reader.GetObjectInstance(type, 0, includingProperties).Instance;

    private static TResult? GetRecordInstance<TResult>(this IDataReader reader)
    {
        object[] values = new object[reader.FieldCount];
        reader.GetValues(values);

        // Convert values to record type
        return (TResult?)typeof(TResult).CreateRecordInstance(values);
    }

    private static TResult? GetTupleInstance<TResult>(this IDataReader reader,
        List<PropertyInfo>? includingProperties = null, int propertiesIndex = 0)
    {
        var types = typeof(TResult).GetGenericArguments();

        // Read values into tuple
        object?[] values = new object[types.Length];
        int startIndex = 0;
        for (int i = 0; i < types.Length; i++)
        {
            if (types[i].IsPrimitive())
                values[i] = reader.GetValue(startIndex++);
            else
                (values[i], startIndex, propertiesIndex) =
                    reader.GetObjectInstance(types[i], startIndex, includingProperties, propertiesIndex);
        }

        // Convert values to tuple
        return (TResult?)Activator.CreateInstance(typeof(TResult), values);
    }

    private static (T? Instance, int EndIndex, int PropertiesIndex) GetObjectInstance<T>(this IDataReader r,
        List<PropertyInfo>? includingProperties = null,
        Func<T>? defaultFunc = null)
    {
        var (obj, endInd, propsIndex) =
            r.GetObjectInstance(typeof(T), 0, includingProperties, 0,
                defaultFunc is null ? null : () => defaultFunc()!);
        return ((T?)obj, endInd, propsIndex);
    }

    private static (object? Instance, int EndIndex, int PropertiesIndex) GetObjectInstance(this IDataReader r,
        Type objectType,
        int startIndex = 0, List<PropertyInfo>? includingProperties = null, int propertiesIndex = 0,
        Func<object>? defaultFunc = null)
    {
        var instance = Activator.CreateInstance(objectType);
        bool anyPropertySet = false;
        var nameProperties = objectType.GetPrimitivePropertyNamesDictionary();
        // PostgreSQL returns unquoted names in lowercase
        var namePropertiesIgnoringCase = new Dictionary<string, PropertyInfo>(StringComparer.OrdinalIgnoreCase);
        foreach (var (name, property) in nameProperties)
            namePropertiesIgnoringCase.TryAdd(name, property);
        int currIndex = startIndex;
        var alreadySettedProperties = new HashSet<string>();

        // Set primitive properties of instance
        while (currIndex < r.FieldCount)
        {
            var fieldName = r.GetName(currIndex);
            if (alreadySettedProperties.Contains(fieldName))
                break;

            if ((nameProperties.TryGetValue(fieldName, out var prop) ||
                 namePropertiesIgnoringCase.TryGetValue(fieldName, out prop)) &&
                // prop.PropertyType.Namespace == "System" &&
                //!prop.PropertyType.IsGenericType(typeof(ICollection<>)) &&
                r[currIndex] != DBNull.Value)
            {
                prop.SetValue(instance, r[currIndex]);
                anyPropertySet = true;
                alreadySettedProperties.Add(fieldName);
            }

            if (prop is null || currIndex == r.FieldCount - 1)
                break;

            currIndex++;
        }

        // Set not primitive properties of instance
        if (includingProperties != null && anyPropertySet)
            while (currIndex < r.FieldCount - 1 &&
                   propertiesIndex < includingProperties.Count)
            {
                var currProp = includingProperties[propertiesIndex++];
                if (currProp.DeclaringType == null || !currProp.DeclaringType.IsAssignableFrom(objectType))
                {
                    propertiesIndex--;
                    break;
                }

                (var objValue, currIndex, propertiesIndex) = r.GetObjectInstance(currProp.PropertyType, currIndex,
                    includingProperties,
                    propertiesIndex,
                    defaultFunc);
                currProp.SetValue(instance, objValue);
                anyPropertySet = true;
            }

        return anyPropertySet ? (instance, currIndex, propertiesIndex) :
            defaultFunc == null ? (default, currIndex, propertiesIndex) : (defaultFunc(), currIndex, propertiesIndex);
    }
}