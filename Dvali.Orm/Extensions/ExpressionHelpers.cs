using DvlSql.Expressions;
using static DvlSql.ExpressionHelpers;

namespace Dvali.Orm.Extensions;

//todo move this class methods to DvlSql.ExpressionHelpers
public static class ExpressionHelpers
{
    public static DvlSqlExpression GetConstantExp(object value) =>
        value switch
        {
            int val => ConstantExp(val),
            long val => ConstantExp(val),
            Guid val => ConstantExp(val),
            string val => ConstantExp(val),
            double val => ConstantExp(val),
            decimal val => ConstantExp(val),
            DateTime val => ConstantExp(val),
            _ => throw new NotImplementedException($"Type is not implemented {value.GetType().Name}")
        };

    /// <summary>
    /// Gets the constant for a key that was converted to a string. PostgreSQL does not compare other types with text.
    /// </summary>
    internal static DvlSqlExpression GetKeyConstantExp(string key, Type keyType)
    {
        keyType = Nullable.GetUnderlyingType(keyType) ?? keyType;
        return GetConstantExp(
            keyType == typeof(int) ? int.Parse(key)
            : keyType == typeof(long) ? long.Parse(key)
            : keyType == typeof(Guid) ? Guid.Parse(key)
            : key);
    }
}