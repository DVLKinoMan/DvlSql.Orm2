using System.Collections;

namespace DvlSql.Orm.Extensions;

public static class TypeHelpers
{
    public static bool IsDefaultTypeValue(object? value) =>
        value switch
        {
            null => true,
            string stringValue => string.IsNullOrEmpty(stringValue),
            int intValue => intValue == 0,
            Guid guidValue => guidValue == Guid.Empty,
            long longValue => longValue == 0,
            byte byteValue => byteValue == 0,
            bool boolValue => boolValue == false,
            short shortValue => shortValue == 0,
            decimal decimalValue => decimalValue == 0,
            _ => throw new NotImplementedException("Unknown type")
        };

    public static bool AreNotEqual(object? a, object? b) => !AreEqual(a, b);

    public static bool AreEqual(object? a, object? b)
    {
        if (a is null || b is null)
            return a == b; // both null = true, else false

        return a.GetType() == b.GetType() &&
               // only consider equal if same type
               a.Equals(b);
    }

    public static Type GetRealType(this Type type) =>
        IsPrimitive(type, false)
            ? type
            : Nullable.GetUnderlyingType(type) is { } notNullTyp
                ? GetRealType(notNullTyp)
                : IsIEnumerable(type)
                    ? GetRealType(type.GenericTypeArguments[0])
                    : type;

    public static bool IsIEnumerable(this Type type) =>
        type.IsGenericType && type.GetInterface(nameof(IEnumerable)) != null;

    public static bool IsPrimitive(this Type type, bool checkUnderlyingType = true) => type.IsPrimitive ||
        type == typeof(string) ||
        type == typeof(decimal) ||
        type == typeof(Guid) ||
        type == typeof(DateTime) ||
        (checkUnderlyingType && Nullable.GetUnderlyingType(type) is { } notNullType &&
         notNullType.IsPrimitive());
}