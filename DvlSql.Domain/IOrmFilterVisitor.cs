namespace DvlSql.Domain;

public interface IOrmFilterVisitor
{
    void Visit(DvlAndFilter andFilter);
    void Visit(DvlOrFilter orFilter);
    void Visit<TValue>(DvlContainsCollectionFilter<TValue> filter);
    void Visit<TValue>(DvlExactMatchFilter<TValue> filter);

    void Visit<TValue>(DvlRangeFilter<TValue> filter)
        where TValue : struct;
}