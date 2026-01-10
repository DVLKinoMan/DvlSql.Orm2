using DvlSql.Expressions;

namespace DvlSql.Domain;

public interface IOrmFilterVisitor
{
    DvlSqlBinaryExpression Visit(DvlAndFilter andFilter);
    DvlSqlBinaryExpression Visit(DvlOrFilter orFilter);
    DvlSqlBinaryExpression Visit<TValue>(DvlContainsCollectionFilter<TValue> filter);
    DvlSqlBinaryExpression Visit<TValue>(DvlExactMatchFilter<TValue> filter);
    DvlSqlBinaryExpression Visit(DvlPatternStringFilter filter);

    DvlSqlBinaryExpression Visit<TValue>(DvlRangeFilter<TValue> filter)
        where TValue : struct;
}