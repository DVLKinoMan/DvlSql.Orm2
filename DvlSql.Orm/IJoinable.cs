using DvlSql.Expressions;

namespace DvlSql.Orm;

public interface IJoinable<T>
    where T : DvlSqlEntityBase
{
    IDvlQueryableWithoutAlias<TInner> ThenJoin<TInner>(IDvlQueryableWithoutAlias<TInner> dbSet,
        out DvlEntityWrapper<TInner> innerDbSet)
        where TInner : DvlSqlEntityBase;

    IDvlQueryableWithoutAlias<TInner> ThenJoin<TInner, TKey>(IDvlQueryableWithoutAlias<TInner> dbSet,
        Func<DvlEntityWrapper<TInner>, DvlSqlComparisonExpression<TKey>> func,
        out DvlEntityWrapper<TInner> innerEntityWrapper)
        where TInner : DvlSqlEntityBase;

    IDvlQueryableWithoutAlias<TInner> ThenJoin<TInner>(IAliasResult<TInner> innerDbSet)
        where TInner : DvlSqlEntityBase;

    IDvlQueryableWithoutAlias<TInner> Join<TOuter, TInner>(DvlEntityWrapper<TOuter> firstEntityWrapper,
        IDvlQueryableWithoutAlias<TInner> secondDbSet,
        out DvlEntityWrapper<TInner> innerEntityWrapper)
        where TInner : DvlSqlEntityBase
        where TOuter : DvlSqlEntityBase;

    IDvlQueryableWithoutAlias<TInner> Join<TOuter, TInner, TKey>(DvlEntityWrapper<TOuter> outerEntityWrapper,
        IDvlQueryableWithoutAlias<TInner> secondDbSet,
        Func<DvlEntityWrapper<TOuter>, DvlEntityWrapper<TInner>, DvlSqlComparisonExpression<TKey>> func,
        out DvlEntityWrapper<TInner> innerEntityWrapper)
        where TInner : DvlSqlEntityBase
        where TOuter : DvlSqlEntityBase;

    IDvlQueryableWithoutAlias<TInner> Join<TOuter, TInner, TKey>(DvlEntityWrapper<TOuter> outerEntityWrapper,
        IDvlQueryableWithoutAlias<TInner> innerDbSet,
        Func<DvlEntityWrapper<TOuter>, DvlSqlMemberExpression<TKey>> outerSelector,
        Func<DvlEntityWrapper<TInner>, DvlSqlMemberExpression<TKey>> innerSelector,
        out DvlEntityWrapper<TInner> innerEntityWrapper)
        where TInner : DvlSqlEntityBase
        where TOuter : DvlSqlEntityBase;

    IDvlQueryableWithoutAlias<TInner> ThenLeftJoin<TInner>(IDvlQueryableWithoutAlias<TInner> dbSet,
        out DvlEntityWrapper<TInner> innerDbSet)
        where TInner : DvlSqlEntityBase;

    IDvlQueryableWithoutAlias<TInner> ThenLeftJoin<TInner, TKey>(IDvlQueryableWithoutAlias<TInner> dbSet,
        Func<DvlEntityWrapper<TInner>, DvlSqlComparisonExpression<TKey>> func,
        out DvlEntityWrapper<TInner> innerEntityWrapper)
        where TInner : DvlSqlEntityBase;

    IDvlQueryableWithoutAlias<TInner> ThenLeftJoin<TInner>(IAliasResult<TInner> innerDbSet)
        where TInner : DvlSqlEntityBase;

    IDvlQueryableWithoutAlias<TInner> LeftJoin<TOuter, TInner>(DvlEntityWrapper<TOuter> firstEntityWrapper,
        IDvlQueryableWithoutAlias<TInner> secondDbSet,
        out DvlEntityWrapper<TInner> innerEntityWrapper)
        where TInner : DvlSqlEntityBase
        where TOuter : DvlSqlEntityBase;

    IDvlQueryableWithoutAlias<TInner> LeftJoin<TOuter, TInner, TKey>(DvlEntityWrapper<TOuter> outerEntityWrapper,
        IDvlQueryableWithoutAlias<TInner> secondDbSet,
        Func<DvlEntityWrapper<TOuter>, DvlEntityWrapper<TInner>, DvlSqlComparisonExpression<TKey>> func,
        out DvlEntityWrapper<TInner> innerEntityWrapper)
        where TInner : DvlSqlEntityBase
        where TOuter : DvlSqlEntityBase;

    IDvlQueryableWithoutAlias<TInner> LeftJoin<TOuter, TInner, TKey>(DvlEntityWrapper<TOuter> outerEntityWrapper,
        IDvlQueryableWithoutAlias<TInner> innerDbSet,
        Func<DvlEntityWrapper<TOuter>, DvlSqlMemberExpression<TKey>> outerSelector,
        Func<DvlEntityWrapper<TInner>, DvlSqlMemberExpression<TKey>> innerSelector,
        out DvlEntityWrapper<TInner> innerEntityWrapper)
        where TInner : DvlSqlEntityBase
        where TOuter : DvlSqlEntityBase;

    IDvlQueryableWithoutAlias<TInner> ThenRightJoin<TInner>(IDvlQueryableWithoutAlias<TInner> dbSet,
        out DvlEntityWrapper<TInner> innerDbSet)
        where TInner : DvlSqlEntityBase;

    IDvlQueryableWithoutAlias<TInner> ThenRightJoin<TInner, TKey>(IDvlQueryableWithoutAlias<TInner> dbSet,
        Func<DvlEntityWrapper<TInner>, DvlSqlComparisonExpression<TKey>> func,
        out DvlEntityWrapper<TInner> innerEntityWrapper)
        where TInner : DvlSqlEntityBase;

    IDvlQueryableWithoutAlias<TInner> ThenRightJoin<TInner>(IAliasResult<TInner> innerDbSet)
        where TInner : DvlSqlEntityBase;

    IDvlQueryableWithoutAlias<TInner> RightJoin<TOuter, TInner>(DvlEntityWrapper<TOuter> firstEntityWrapper,
        IDvlQueryableWithoutAlias<TInner> secondDbSet,
        out DvlEntityWrapper<TInner> innerEntityWrapper)
        where TInner : DvlSqlEntityBase
        where TOuter : DvlSqlEntityBase;

    IDvlQueryableWithoutAlias<TInner> RightJoin<TOuter, TInner, TKey>(DvlEntityWrapper<TOuter> outerEntityWrapper,
        IDvlQueryableWithoutAlias<TInner> secondDbSet,
        Func<DvlEntityWrapper<TOuter>, DvlEntityWrapper<TInner>, DvlSqlComparisonExpression<TKey>> func,
        out DvlEntityWrapper<TInner> innerEntityWrapper)
        where TInner : DvlSqlEntityBase
        where TOuter : DvlSqlEntityBase;

    IDvlQueryableWithoutAlias<TInner> RightJoin<TOuter, TInner, TKey>(DvlEntityWrapper<TOuter> outerEntityWrapper,
        IDvlQueryableWithoutAlias<TInner> innerDbSet,
        Func<DvlEntityWrapper<TOuter>, DvlSqlMemberExpression<TKey>> outerSelector,
        Func<DvlEntityWrapper<TInner>, DvlSqlMemberExpression<TKey>> innerSelector,
        out DvlEntityWrapper<TInner> innerEntityWrapper)
        where TInner : DvlSqlEntityBase
        where TOuter : DvlSqlEntityBase;
}