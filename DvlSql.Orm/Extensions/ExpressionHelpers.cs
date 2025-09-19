using DvlSql.Expressions;
using static DvlSql.ExpressionHelpers;

namespace DvlSql.Orm.Extensions;

//todo move this class methods to DvlSql.ExpressionHelpers
public static class ExpressionHelpers
{
    public static DvlSqlExpression GetConstantExp(object value) =>
        value switch
        {
            int val => ConstantExp(val),
            Guid val => ConstantExp(val),
            string val => ConstantExp(val),
            double val => ConstantExp(val),
            decimal val => ConstantExp(val),
            DateTime val => ConstantExp(val),
            _ => throw new NotImplementedException($"Type is not implemented {value.GetType().Name}")
        };
}