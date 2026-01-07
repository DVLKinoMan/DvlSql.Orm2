using System.Reflection;

namespace DvlSql.Orm.Extensions;

public static class ReflectionHelpers
{
    public static object? CallGenericMethod<TClass>(TClass instance, string methodName,
        Func<MethodInfo, bool> methodFilter,
        Type[] typeArguments,
        params object?[] values)
    {
        var method = typeof(TClass).GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            .Where(m => m.Name == methodName)
            .FirstOrDefault(methodFilter);

        if (method == null)
            throw new InvalidOperationException("Matching method not found.");

        var generic = method.MakeGenericMethod(typeArguments);
        return generic.Invoke(instance, values);
    }
    
    public static object? CallGenericMethod(object instance, Type type, string methodName,
        Func<MethodInfo, bool> methodFilter,
        Type[] typeArguments,
        params object?[] values)
    {
        var method = type.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            .Where(m => m.Name == methodName)
            .FirstOrDefault(methodFilter);

        if (method == null)
            throw new InvalidOperationException("Matching method not found.");

        var generic = method.MakeGenericMethod(typeArguments);
        return generic.Invoke(instance, values);
    }
}