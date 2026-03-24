using DvlSql.Expressions;

namespace DvlSql.Orm;

//todo: maybe move this to different project
public static class TypeExtensions
{
    public static DvlSqlConstantExpression<string> ToConstant(this string value)
        => (DvlSqlConstantExpression<string>)value;
    public static DvlSqlConstantExpression<Guid> ToConstant(this Guid value)
        => (DvlSqlConstantExpression<Guid>)value;
    public static DvlSqlConstantExpression<int> ToConstant(this int value)
        => (DvlSqlConstantExpression<int>)value;
    public static DvlSqlConstantExpression<double> ToConstant(this double value)
        => (DvlSqlConstantExpression<double>)value;
    public static DvlSqlConstantExpression<DateTime> ToConstant(this DateTime value)
        => (DvlSqlConstantExpression<DateTime>)value;
}
