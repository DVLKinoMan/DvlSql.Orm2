using System.Exts;
using System.Reflection;

namespace DvlSql.Orm.Extensions;

internal static class TupleHelpers
{
    /// <summary>
    /// Returns desired type instances from tuple
    /// </summary>
    /// <param name="instances"></param>
    /// <param name="desiredType"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public static IEnumerable<List<object>> GetInstancesFromTuple<T>(List<T?> instances, Type desiredType)
    {
        if (!typeof(T).IsTuple())
            throw new InvalidOperationException("T must be a tuple");

        foreach (var field in typeof(T).GetFields(BindingFlags.Public | BindingFlags.Instance))
        {
            if (!desiredType.IsAssignableFrom(field.FieldType))
                continue;
            
            var convertedList = instances.Select(i => field.GetValue(i)).ConvertToConcreteList(field.FieldType);

            yield return ((IEnumerable<object>)convertedList).ToList();
        }
    }
}