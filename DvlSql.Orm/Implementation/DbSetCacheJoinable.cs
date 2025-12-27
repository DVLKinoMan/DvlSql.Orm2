using System.ComponentModel;
using DvlSql.Expressions;
using DvlSql.Orm.Extensions;
using static DvlSql.ExpressionHelpers;

namespace DvlSql.Orm.Implementation;

internal partial class DbSetCache<TEntity>
{
    protected enum JoinType
    {
        Inner,
        Left,
        Right
    }

    public override IDvlQueryableWithoutAlias<TInner> ThenJoin<TInner>(IDvlQueryableWithoutAlias<TInner> dbSet,
        out DvlEntityWrapper<TInner> innerEntity)
    {
        innerEntity = DvlEntityWrapper<TInner>.Create(NameProvider);
        AddAutomaticJoin(CurrentEntityWrapper, innerEntity);
        return new DbSetCache<TInner>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper,
            FullSelectExpressionBuilder, innerEntity,
            Includes);
    }

    public override IDvlQueryableWithoutAlias<TInner> ThenJoin<TInner, TKey>(IDvlQueryableWithoutAlias<TInner> dbSet,
        Func<DvlEntityWrapper<TInner>, DvlSqlComparisonExpression<TKey>> func,
        out DvlEntityWrapper<TInner> innerEntityWrapper)
    {
        innerEntityWrapper = DvlEntityWrapper<TInner>.Create(NameProvider);
        FullSelectExpressionBuilder.AddJoin(DvlSqlCache.GetTableName<TInner>(),
            NameProvider.GetName(innerEntityWrapper),
            func(innerEntityWrapper));
        return new DbSetCache<TInner>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper,
            FullSelectExpressionBuilder, innerEntityWrapper,
            Includes);
    }

    public override IDvlQueryableWithoutAlias<TInner> ThenJoin<TInner>(IAliasResult<TInner> innerDbSet)
    {
        AddAutomaticJoin(CurrentEntityWrapper, innerDbSet.GetCurrentEntityWrapper());
        return new DbSetCache<TInner>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper,
            FullSelectExpressionBuilder,
            innerDbSet.GetCurrentEntityWrapper());
    }

    public override IDvlQueryableWithoutAlias<TInner> Join<TOuter, TInner>(DvlEntityWrapper<TOuter> firstEntityWrapper,
        IDvlQueryableWithoutAlias<TInner> secondDbSet, out DvlEntityWrapper<TInner> innerEntityWrapper)
    {
        innerEntityWrapper = DvlEntityWrapper<TInner>.Create(NameProvider);
        AddAutomaticJoin(firstEntityWrapper, innerEntityWrapper);
        return new DbSetCache<TInner>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper,
            FullSelectExpressionBuilder, innerEntityWrapper,
            Includes);
    }

    protected static void AddAutomaticJoin(
        DvlEntityWrapper outer,
        DvlEntityWrapper inner,
        IFullSelectExpressionBuilder fullSelectExpressionBuilder,
        IDvlSqlCache dvlSqlCache,
        INameProvider nameProvider,
        DvlSqlDbContextOptions options,
        JoinType joinType = JoinType.Inner)
    {
        if (!typeof(DvlSqlEntityBase).IsAssignableFrom(outer.Type) ||
            !typeof(DvlSqlEntityBase).IsAssignableFrom(inner.Type))
            throw new InvalidEnumArgumentException("Type must be derived from DvlSqlEntityBase");

        var (propOuter, propInner) =
            EntityRelationshipHelper.GetForeignKeyProperty(outer.Type, inner.Type, options.ForeignKeyPattern,
                    options.ForeignKeyTypeReplacer) switch
                {
                    null => (EntityRelationshipHelper.GetPrimaryKeyProperty(outer.Type, options.PrimaryKeyPattern),
                        EntityRelationshipHelper.GetForeignKeyProperty(inner.Type, outer.Type,
                            options.ForeignKeyPattern,
                            options.ForeignKeyTypeReplacer) ??
                        throw new InvalidOperationException("Cannot get foreign key relationship")),
                    { } p => (p, EntityRelationshipHelper.GetPrimaryKeyProperty(inner.Type, options.PrimaryKeyPattern))
                };

        var outerRealType = TypeHelpers.GetRealType(propOuter.PropertyType);
        var innerRealType = TypeHelpers.GetRealType(propInner.PropertyType);

        if (outerRealType != innerRealType)
            throw new ApplicationException("Incompatible relationship types");

        switch (outerRealType)
        {
            case { } t when t == typeof(Guid):
                AddJoin<Guid>(nameProvider.GetName(outer, propOuter), nameProvider.GetName(inner, propInner));
                break;
            case { } t when t == typeof(int):
                AddJoin<int>(nameProvider.GetName(outer, propOuter), nameProvider.GetName(inner, propInner));
                break;
            case { } t when t == typeof(string):
                AddJoin<string>(nameProvider.GetName(outer, propOuter), nameProvider.GetName(inner, propInner));
                break;
            case { } t when t == typeof(long):
                AddJoin<long>(nameProvider.GetName(outer, propOuter), nameProvider.GetName(inner, propInner));
                break;
            default:
                throw new NotImplementedException("Foreign key type was not implemented for join");
        }

        return;

        void AddJoin<TKey>(string leftMember, string rightMember)
        {
            switch (joinType)
            {
                case JoinType.Inner:
                    fullSelectExpressionBuilder.AddJoin(dvlSqlCache.GetTableName(inner.Type),
                        nameProvider.GetName(inner),
                        MemberExp<TKey>(leftMember) == MemberExp<TKey>(rightMember));
                    break;
                case JoinType.Left:
                    fullSelectExpressionBuilder.AddLeftJoin(dvlSqlCache.GetTableName(inner.Type),
                        nameProvider.GetName(inner),
                        MemberExp<TKey>(leftMember) == MemberExp<TKey>(rightMember));
                    break;
                case JoinType.Right:
                    fullSelectExpressionBuilder.AddRightJoin(dvlSqlCache.GetTableName(inner.Type),
                        nameProvider.GetName(inner),
                        MemberExp<TKey>(leftMember) == MemberExp<TKey>(rightMember));
                    break;
                default:
                    throw new NotImplementedException("Unknown join type");
            }
        }
    }

    protected void AddAutomaticJoin<TOuter, TInner>(DvlEntityWrapper<TOuter> outer, DvlEntityWrapper<TInner> inner,
        JoinType joinType = JoinType.Inner)
        where TOuter : DvlSqlEntityBase
        where TInner : DvlSqlEntityBase
    {
        var (propOuter, propInner) =
            EntityRelationshipHelper.GetForeignKeyProperty<TOuter, TInner>(Options.ForeignKeyPattern,
                    Options.ForeignKeyTypeReplacer) switch
                {
                    null => (EntityRelationshipHelper.GetPrimaryKeyProperty<TOuter>(Options.PrimaryKeyPattern),
                        EntityRelationshipHelper.GetForeignKeyProperty<TInner, TOuter>(Options.ForeignKeyPattern,
                            Options.ForeignKeyTypeReplacer) ??
                        throw new InvalidOperationException("Cannot get foreign key relationship")),
                    { } p => (p, EntityRelationshipHelper.GetPrimaryKeyProperty<TInner>(Options.PrimaryKeyPattern))
                };

        var outerRealType = TypeHelpers.GetRealType(propOuter.PropertyType);
        var innerRealType = TypeHelpers.GetRealType(propInner.PropertyType);

        if (innerRealType != outerRealType)
            throw new ApplicationException("Incompatible relationship types");

        switch (outerRealType)
        {
            case { } t when t == typeof(Guid):
                AddJoin<Guid>(NameProvider.GetName(outer, propOuter), NameProvider.GetName(inner, propInner));
                break;
            case { } t when t == typeof(int):
                AddJoin<int>(NameProvider.GetName(outer, propOuter), NameProvider.GetName(inner, propInner));
                break;
            case { } t when t == typeof(string):
                AddJoin<string>(NameProvider.GetName(outer, propOuter), NameProvider.GetName(inner, propInner));
                break;
            case { } t when t == typeof(long):
                AddJoin<long>(NameProvider.GetName(outer, propOuter), NameProvider.GetName(inner, propInner));
                break;
            default:
                throw new NotImplementedException("Foreign key type was not implemented for join");
        }

        return;

        void AddJoin<TKey>(string leftMember, string rightMember)
        {
            switch (joinType)
            {
                case JoinType.Inner:
                    FullSelectExpressionBuilder.AddJoin(DvlSqlCache.GetTableName<TInner>(),
                        NameProvider.GetName(inner),
                        MemberExp<TKey>(leftMember) == MemberExp<TKey>(rightMember));
                    break;
                case JoinType.Left:
                    FullSelectExpressionBuilder.AddLeftJoin(DvlSqlCache.GetTableName<TInner>(),
                        NameProvider.GetName(inner),
                        MemberExp<TKey>(leftMember) == MemberExp<TKey>(rightMember));
                    break;
                case JoinType.Right:
                    FullSelectExpressionBuilder.AddRightJoin(DvlSqlCache.GetTableName<TInner>(),
                        NameProvider.GetName(inner),
                        MemberExp<TKey>(leftMember) == MemberExp<TKey>(rightMember));
                    break;
                default:
                    throw new NotImplementedException("Unknown join type");
            }
        }
    }

    public override IDvlQueryableWithoutAlias<TInner> Join<TOuter, TInner, TKey>(
        DvlEntityWrapper<TOuter> outerEntityWrapper,
        IDvlQueryableWithoutAlias<TInner> secondDbSet,
        Func<DvlEntityWrapper<TOuter>, DvlEntityWrapper<TInner>, DvlSqlComparisonExpression<TKey>> func,
        out DvlEntityWrapper<TInner> innerEntityWrapper)
    {
        innerEntityWrapper = DvlEntityWrapper<TInner>.Create(NameProvider);
        FullSelectExpressionBuilder.AddJoin(DvlSqlCache.GetTableName<TInner>(),
            NameProvider.GetName(innerEntityWrapper),
            func(outerEntityWrapper, innerEntityWrapper));
        return new DbSetCache<TInner>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper,
            FullSelectExpressionBuilder, innerEntityWrapper,
            Includes);
    }

    public override IDvlQueryableWithoutAlias<TInner> Join<TOuter, TInner, TKey>(
        DvlEntityWrapper<TOuter> outerEntityWrapper,
        IDvlQueryableWithoutAlias<TInner> innerDbSet,
        Func<DvlEntityWrapper<TOuter>, DvlSqlMemberExpression<TKey>> outerSelector,
        Func<DvlEntityWrapper<TInner>, DvlSqlMemberExpression<TKey>> innerSelector,
        out DvlEntityWrapper<TInner> innerEntityWrapper)
    {
        innerEntityWrapper = DvlEntityWrapper<TInner>.Create(NameProvider);
        FullSelectExpressionBuilder.AddJoin(DvlSqlCache.GetTableName<TInner>(),
            NameProvider.GetName(innerEntityWrapper),
            outerSelector(outerEntityWrapper) == innerSelector(innerEntityWrapper));
        return new DbSetCache<TInner>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper,
            FullSelectExpressionBuilder, innerEntityWrapper,
            Includes);
    }

    public override IDvlQueryableWithoutAlias<TInner> ThenLeftJoin<TInner>(IDvlQueryableWithoutAlias<TInner> dbSet,
        out DvlEntityWrapper<TInner> innerEntity)
    {
        innerEntity = DvlEntityWrapper<TInner>.Create(NameProvider);
        AddAutomaticJoin(CurrentEntityWrapper, innerEntity, JoinType.Left);
        return new DbSetCache<TInner>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper,
            FullSelectExpressionBuilder,
            innerEntity,
            Includes);
    }

    public override IDvlQueryableWithoutAlias<TInner> ThenLeftJoin<TInner, TKey>(
        IDvlQueryableWithoutAlias<TInner> dbSet, Func<DvlEntityWrapper<TInner>, DvlSqlComparisonExpression<TKey>> func,
        out DvlEntityWrapper<TInner> innerEntityWrapper)
    {
        innerEntityWrapper = DvlEntityWrapper<TInner>.Create(NameProvider);
        FullSelectExpressionBuilder.AddLeftJoin(DvlSqlCache.GetTableName<TInner>(),
            NameProvider.GetName(innerEntityWrapper),
            func(innerEntityWrapper));
        return new DbSetCache<TInner>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper,
            FullSelectExpressionBuilder,
            innerEntityWrapper,
            Includes);
    }

    public override IDvlQueryableWithoutAlias<TInner> ThenLeftJoin<TInner>(IAliasResult<TInner> innerDbSet)
    {
        AddAutomaticJoin(CurrentEntityWrapper, innerDbSet.GetCurrentEntityWrapper(), JoinType.Left);
        return new DbSetCache<TInner>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper,
            FullSelectExpressionBuilder,
            innerDbSet.GetCurrentEntityWrapper(), Includes);
    }

    public override IDvlQueryableWithoutAlias<TInner> LeftJoin<TOuter, TInner>(
        DvlEntityWrapper<TOuter> firstEntityWrapper,
        IDvlQueryableWithoutAlias<TInner> secondDbSet, out DvlEntityWrapper<TInner> innerEntityWrapper)
    {
        innerEntityWrapper = DvlEntityWrapper<TInner>.Create(NameProvider);
        AddAutomaticJoin(firstEntityWrapper, innerEntityWrapper, JoinType.Left);
        return new DbSetCache<TInner>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper,
            FullSelectExpressionBuilder,
            innerEntityWrapper,
            Includes);
    }

    public override IDvlQueryableWithoutAlias<TInner> LeftJoin<TOuter, TInner, TKey>(
        DvlEntityWrapper<TOuter> outerEntityWrapper,
        IDvlQueryableWithoutAlias<TInner> secondDbSet,
        Func<DvlEntityWrapper<TOuter>, DvlEntityWrapper<TInner>, DvlSqlComparisonExpression<TKey>> func,
        out DvlEntityWrapper<TInner> innerEntityWrapper)
    {
        innerEntityWrapper = DvlEntityWrapper<TInner>.Create(NameProvider);
        FullSelectExpressionBuilder.AddLeftJoin(DvlSqlCache.GetTableName<TInner>(),
            NameProvider.GetName(innerEntityWrapper),
            func(outerEntityWrapper, innerEntityWrapper));
        return new DbSetCache<TInner>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper,
            FullSelectExpressionBuilder,
            innerEntityWrapper,
            Includes);
    }

    public override IDvlQueryableWithoutAlias<TInner> LeftJoin<TOuter, TInner, TKey>(
        DvlEntityWrapper<TOuter> outerEntityWrapper,
        IDvlQueryableWithoutAlias<TInner> innerDbSet,
        Func<DvlEntityWrapper<TOuter>, DvlSqlMemberExpression<TKey>> outerSelector,
        Func<DvlEntityWrapper<TInner>, DvlSqlMemberExpression<TKey>> innerSelector,
        out DvlEntityWrapper<TInner> innerEntityWrapper)
    {
        innerEntityWrapper = DvlEntityWrapper<TInner>.Create(NameProvider);
        FullSelectExpressionBuilder.AddLeftJoin(DvlSqlCache.GetTableName<TInner>(),
            NameProvider.GetName(innerEntityWrapper),
            outerSelector(outerEntityWrapper) == innerSelector(innerEntityWrapper));
        return new DbSetCache<TInner>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper,
            FullSelectExpressionBuilder,
            innerEntityWrapper,
            Includes);
    }

    public override IDvlQueryableWithoutAlias<TInner> ThenRightJoin<TInner>(IDvlQueryableWithoutAlias<TInner> dbSet,
        out DvlEntityWrapper<TInner> innerEntity)
    {
        innerEntity = DvlEntityWrapper<TInner>.Create(NameProvider);
        AddAutomaticJoin(CurrentEntityWrapper, innerEntity, JoinType.Right);
        return new DbSetCache<TInner>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper,
            FullSelectExpressionBuilder,
            innerEntity,
            Includes);
    }

    public override IDvlQueryableWithoutAlias<TInner> ThenRightJoin<TInner, TKey>(
        IDvlQueryableWithoutAlias<TInner> dbSet, Func<DvlEntityWrapper<TInner>, DvlSqlComparisonExpression<TKey>> func,
        out DvlEntityWrapper<TInner> innerEntityWrapper)
    {
        innerEntityWrapper = DvlEntityWrapper<TInner>.Create(NameProvider);
        FullSelectExpressionBuilder.AddRightJoin(DvlSqlCache.GetTableName<TInner>(),
            NameProvider.GetName(innerEntityWrapper),
            func(innerEntityWrapper));
        return new DbSetCache<TInner>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper,
            FullSelectExpressionBuilder,
            innerEntityWrapper,
            Includes);
    }

    public override IDvlQueryableWithoutAlias<TInner> ThenRightJoin<TInner>(IAliasResult<TInner> innerDbSet)
    {
        AddAutomaticJoin(CurrentEntityWrapper, innerDbSet.GetCurrentEntityWrapper(), JoinType.Right);
        return new DbSetCache<TInner>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper,
            FullSelectExpressionBuilder,
            innerDbSet.GetCurrentEntityWrapper(), Includes);
    }

    public override IDvlQueryableWithoutAlias<TInner> RightJoin<TOuter, TInner>(
        DvlEntityWrapper<TOuter> firstEntityWrapper,
        IDvlQueryableWithoutAlias<TInner> secondDbSet, out DvlEntityWrapper<TInner> innerEntityWrapper)
    {
        innerEntityWrapper = DvlEntityWrapper<TInner>.Create(NameProvider);
        AddAutomaticJoin(firstEntityWrapper, innerEntityWrapper, JoinType.Right);
        return new DbSetCache<TInner>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper,
            FullSelectExpressionBuilder,
            innerEntityWrapper,
            Includes);
    }

    public override IDvlQueryableWithoutAlias<TInner> RightJoin<TOuter, TInner, TKey>(
        DvlEntityWrapper<TOuter> outerEntityWrapper,
        IDvlQueryableWithoutAlias<TInner> secondDbSet,
        Func<DvlEntityWrapper<TOuter>, DvlEntityWrapper<TInner>, DvlSqlComparisonExpression<TKey>> func,
        out DvlEntityWrapper<TInner> innerEntityWrapper)
    {
        innerEntityWrapper = DvlEntityWrapper<TInner>.Create(NameProvider);
        FullSelectExpressionBuilder.AddRightJoin(DvlSqlCache.GetTableName<TInner>(),
            NameProvider.GetName(innerEntityWrapper),
            func(outerEntityWrapper, innerEntityWrapper));
        return new DbSetCache<TInner>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper,
            FullSelectExpressionBuilder,
            innerEntityWrapper,
            Includes);
    }

    public override IDvlQueryableWithoutAlias<TInner> RightJoin<TOuter, TInner, TKey>(
        DvlEntityWrapper<TOuter> outerEntityWrapper,
        IDvlQueryableWithoutAlias<TInner> innerDbSet,
        Func<DvlEntityWrapper<TOuter>, DvlSqlMemberExpression<TKey>> outerSelector,
        Func<DvlEntityWrapper<TInner>, DvlSqlMemberExpression<TKey>> innerSelector,
        out DvlEntityWrapper<TInner> innerEntityWrapper)
    {
        innerEntityWrapper = DvlEntityWrapper<TInner>.Create(NameProvider);
        FullSelectExpressionBuilder.AddRightJoin(DvlSqlCache.GetTableName<TInner>(),
            NameProvider.GetName(innerEntityWrapper),
            outerSelector(outerEntityWrapper) == innerSelector(innerEntityWrapper));
        return new DbSetCache<TInner>(DvlSql, DvlSqlCache, NameProvider, Options, DtoMapper,
            FullSelectExpressionBuilder,
            innerEntityWrapper,
            Includes);
    }
}