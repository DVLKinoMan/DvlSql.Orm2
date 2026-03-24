using DvlSql.Expressions;
using System.Linq.Expressions;

namespace DvlSql.Orm;

public abstract class DvlEntityWrapper<T>(string memberName) : DvlSqlMemberExpression<T>(memberName)
    where T : DvlSqlEntityBase
{
    internal static DvlEntityWrapper<T> Create(INameProvider nameProvider)
    {
        return new DvlEntityWrapperInternal<T>(nameProvider, Guid.NewGuid());
    }

    public abstract Guid GetIdentifier();
    public abstract DvlSqlMemberExpression<TValue> MemberExp<TValue>(Expression<Func<T, TValue>> selector);

    #region Aggregate Expressions
    
    public abstract DvlSqlAverageExpressionInt AverageExp(Expression<Func<T, int>> selector);
    public abstract DvlSqlAverageExpressionLong AverageExp(Expression<Func<T, long>> selector);
    public abstract DvlSqlAverageExpressionDouble AverageExp(Expression<Func<T, double>> selector);
    public abstract DvlSqlAverageExpressionDecimal AverageExp(Expression<Func<T, decimal>> selector);
    public abstract DvlSqlAverageExpressionInt AverageExp(Expression<Func<T, int?>> selector);
    public abstract DvlSqlAverageExpressionLong AverageExp(Expression<Func<T, long?>> selector);
    public abstract DvlSqlAverageExpressionDouble AverageExp(Expression<Func<T, double?>> selector);
    public abstract DvlSqlAverageExpressionDecimal AverageExp(Expression<Func<T, decimal?>> selector);
    
    public abstract DvlSqlSumExpressionInt SumExp(Expression<Func<T, int>> selector);
    public abstract DvlSqlSumExpressionLong SumExp(Expression<Func<T, long>> selector);
    public abstract DvlSqlSumExpressionDouble SumExp(Expression<Func<T, double>> selector);
    public abstract DvlSqlSumExpressionDecimal SumExp(Expression<Func<T, decimal>> selector);
    public abstract DvlSqlSumExpressionInt SumExp(Expression<Func<T, int?>> selector);
    public abstract DvlSqlSumExpressionLong SumExp(Expression<Func<T, long?>> selector);
    public abstract DvlSqlSumExpressionDouble SumExp(Expression<Func<T, double?>> selector);
    public abstract DvlSqlSumExpressionDecimal SumExp(Expression<Func<T, decimal?>> selector);
    
    public abstract DvlSqlCountExpressionString CountAllExp();
    public abstract DvlSqlCountExpressionString CountExp(Expression<Func<T, string>> selector);
    public abstract DvlSqlCountExpressionGuid CountExp(Expression<Func<T, Guid>> selector);
    public abstract DvlSqlCountExpressionInt CountExp(Expression<Func<T, int>> selector);
    public abstract DvlSqlCountExpressionLong CountExp(Expression<Func<T, long>> selector);
    public abstract DvlSqlCountExpressionDouble CountExp(Expression<Func<T, double>> selector);
    public abstract DvlSqlCountExpressionDecimal CountExp(Expression<Func<T, decimal>> selector);
    public abstract DvlSqlCountExpressionDateTime CountExp(Expression<Func<T, DateTime>> selector);
    public abstract DvlSqlCountExpressionGuid CountExp(Expression<Func<T, Guid?>> selector);
    public abstract DvlSqlCountExpressionInt CountExp(Expression<Func<T, int?>> selector);
    public abstract DvlSqlCountExpressionLong CountExp(Expression<Func<T, long?>> selector);
    public abstract DvlSqlCountExpressionDouble CountExp(Expression<Func<T, double?>> selector);
    public abstract DvlSqlCountExpressionDecimal CountExp(Expression<Func<T, decimal?>> selector);
    public abstract DvlSqlCountExpressionDateTime CountExp(Expression<Func<T, DateTime?>> selector);

    public abstract DvlSqlMinExpressionString MinExp(Expression<Func<T, string>> selector);
    public abstract DvlSqlMinExpressionInt MinExp(Expression<Func<T, int>> selector);
    public abstract DvlSqlMinExpressionLong MinExp(Expression<Func<T, long>> selector);
    public abstract DvlSqlMinExpressionDouble MinExp(Expression<Func<T, double>> selector);
    public abstract DvlSqlMinExpressionDecimal MinExp(Expression<Func<T, decimal>> selector);
    public abstract DvlSqlMinExpressionDateTime MinExp(Expression<Func<T, DateTime>> selector);
    public abstract DvlSqlMinExpressionInt MinExp(Expression<Func<T, int?>> selector);
    public abstract DvlSqlMinExpressionLong MinExp(Expression<Func<T, long?>> selector);
    public abstract DvlSqlMinExpressionDouble MinExp(Expression<Func<T, double?>> selector);
    public abstract DvlSqlMinExpressionDecimal MinExp(Expression<Func<T, decimal?>> selector);
    public abstract DvlSqlMinExpressionDateTime MinExp(Expression<Func<T, DateTime?>> selector);

    public abstract DvlSqlMaxExpressionString MaxExp(Expression<Func<T, string>> selector);
    public abstract DvlSqlMaxExpressionInt MaxExp(Expression<Func<T, int>> selector);
    public abstract DvlSqlMaxExpressionLong MaxExp(Expression<Func<T, long>> selector);
    public abstract DvlSqlMaxExpressionDouble MaxExp(Expression<Func<T, double>> selector);
    public abstract DvlSqlMaxExpressionDecimal MaxExp(Expression<Func<T, decimal>> selector);
    public abstract DvlSqlMaxExpressionDateTime MaxExp(Expression<Func<T, DateTime>> selector);
    public abstract DvlSqlMaxExpressionInt MaxExp(Expression<Func<T, int?>> selector);
    public abstract DvlSqlMaxExpressionLong MaxExp(Expression<Func<T, long?>> selector);
    public abstract DvlSqlMaxExpressionDouble MaxExp(Expression<Func<T, double?>> selector);
    public abstract DvlSqlMaxExpressionDecimal MaxExp(Expression<Func<T, decimal?>> selector);
    public abstract DvlSqlMaxExpressionDateTime MaxExp(Expression<Func<T, DateTime?>> selector);

#endregion

    public abstract DvlSqlMemberExpressionInt MemberExp(Expression<Func<T, int>> selector);
    public abstract DvlSqlMemberExpressionLong MemberExp(Expression<Func<T, long>> selector);
    public abstract DvlSqlMemberExpressionString MemberExp(Expression<Func<T, string>> selector);
    public abstract DvlSqlMemberExpressionGuid MemberExp(Expression<Func<T, Guid>> selector);
    public abstract DvlSqlMemberExpressionDouble MemberExp(Expression<Func<T, double>> selector);
    public abstract DvlSqlMemberExpressionBool MemberExp(Expression<Func<T, bool>> selector);
    public abstract DvlSqlMemberExpressionByte MemberExp(Expression<Func<T, byte>> selector);
    public abstract DvlSqlMemberExpressionDateTime MemberExp(Expression<Func<T, DateTime>> selector);

    public abstract DvlSqlMemberExpressionInt MemberExp(Expression<Func<T, int?>> selector);
    public abstract DvlSqlMemberExpressionGuid MemberExp(Expression<Func<T, Guid?>> selector);
    public abstract DvlSqlMemberExpressionLong MemberExp(Expression<Func<T, long?>> selector);
    public abstract DvlSqlMemberExpressionDouble MemberExp(Expression<Func<T, double?>> selector);
    public abstract DvlSqlMemberExpressionBool MemberExp(Expression<Func<T, bool?>> selector);
    public abstract DvlSqlMemberExpressionByte MemberExp(Expression<Func<T, byte?>> selector);
    public abstract DvlSqlMemberExpressionDateTime MemberExp(Expression<Func<T, DateTime?>> selector);

    public abstract DvlSqlBinaryExpression IsNullExp<TValue>(Expression<Func<T, TValue>> selector);
    public abstract DvlSqlBinaryExpression IsNotNullExp<TValue>(Expression<Func<T, TValue>> selector);
    public abstract DvlSqlBinaryExpression IsTrueExp(Expression<Func<T, bool>> selector);
    public abstract DvlSqlBinaryExpression IsFalseExp(Expression<Func<T, bool>> selector);
    public abstract DvlSqlBinaryExpression InExp<TValue>(Expression<Func<T, TValue>> selector, params TValue[] values);

    public void Deconstruct(out Type type, out Guid identifier)
    {
        type = typeof(T);
        identifier = GetIdentifier();
    }

    public DvlEntityWrapper GetStruct() => new DvlEntityWrapper(typeof(T), GetIdentifier());
}

public class DvlSqlMemberStringExpression : DvlSqlMemberExpression<string>
{
    public DvlSqlMemberStringExpression(string memberName) : base(memberName)
    {
    }
}

public record DvlEntityWrapper(Type Type, Guid Identifier);

internal class DvlEntityWrapperInternal<T>(INameProvider nameProvider, Guid identifier)
    : DvlEntityWrapper<T>(nameProvider.GetName<T>(identifier))
    where T : DvlSqlEntityBase
{
    private readonly INameProvider _nameProvider = nameProvider;
    private readonly Guid _identifier = identifier;

    public override Guid GetIdentifier()
    {
        return _identifier;
    }

    public override DvlSqlMemberExpression<TValue> MemberExp<TValue>(Expression<Func<T, TValue>> selector)
    {
        return ExpressionHelpers.MemberExp<TValue>(_nameProvider.GetName(this, selector));
    }

    #region Aggregate Function Expressions

    public override DvlSqlAverageExpressionInt AverageExp(Expression<Func<T, int>> selector)
    {
        return ExpressionHelpers.AverageExpInt(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlAverageExpressionLong AverageExp(Expression<Func<T, long>> selector)
    {
        return ExpressionHelpers.AverageExpLong(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlAverageExpressionDouble AverageExp(Expression<Func<T, double>> selector)
    {
        return ExpressionHelpers.AverageExpDouble(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlAverageExpressionDecimal AverageExp(Expression<Func<T, decimal>> selector)
    {
        return ExpressionHelpers.AverageExpDecimal(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlAverageExpressionInt AverageExp(Expression<Func<T, int?>> selector)
    {
        return ExpressionHelpers.AverageExpInt(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlAverageExpressionLong AverageExp(Expression<Func<T, long?>> selector)
    {
        return ExpressionHelpers.AverageExpLong(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlAverageExpressionDouble AverageExp(Expression<Func<T, double?>> selector)
    {
        return ExpressionHelpers.AverageExpDouble(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlAverageExpressionDecimal AverageExp(Expression<Func<T, decimal?>> selector)
    {
        return ExpressionHelpers.AverageExpDecimal(_nameProvider.GetName(this, selector));
    }
    
    public override DvlSqlSumExpressionInt SumExp(Expression<Func<T, int>> selector)
    {
        return ExpressionHelpers.SumExpInt(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlSumExpressionLong SumExp(Expression<Func<T, long>> selector)
    {
        return ExpressionHelpers.SumExpLong(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlSumExpressionDouble SumExp(Expression<Func<T, double>> selector)
    {
        return ExpressionHelpers.SumExpDouble(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlSumExpressionDecimal SumExp(Expression<Func<T, decimal>> selector)
    {
        return ExpressionHelpers.SumExpDecimal(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlSumExpressionInt SumExp(Expression<Func<T, int?>> selector)
    {
        return ExpressionHelpers.SumExpInt(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlSumExpressionLong SumExp(Expression<Func<T, long?>> selector)
    {
        return ExpressionHelpers.SumExpLong(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlSumExpressionDouble SumExp(Expression<Func<T, double?>> selector)
    {
        return ExpressionHelpers.SumExpDouble(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlSumExpressionDecimal SumExp(Expression<Func<T, decimal?>> selector)
    {
        return ExpressionHelpers.SumExpDecimal(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlCountExpressionString CountAllExp()
    {
        return ExpressionHelpers.CountAllExpString();
    }

    public override DvlSqlCountExpressionString CountExp(Expression<Func<T, string>> selector)
    {
        return ExpressionHelpers.CountExpString(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMinExpressionString MinExp(Expression<Func<T, string>> selector)
    {
        return ExpressionHelpers.MinExpString(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMinExpressionInt MinExp(Expression<Func<T, int>> selector)
    {
        return ExpressionHelpers.MinExpInt(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMinExpressionLong MinExp(Expression<Func<T, long>> selector)
    {
        return ExpressionHelpers.MinExpLong(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMinExpressionDouble MinExp(Expression<Func<T, double>> selector)
    {
        return ExpressionHelpers.MinExpDouble(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMinExpressionDecimal MinExp(Expression<Func<T, decimal>> selector)
    {
        return ExpressionHelpers.MinExpDecimal(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMinExpressionDateTime MinExp(Expression<Func<T, DateTime>> selector)
    {
        return ExpressionHelpers.MinExpDateTime(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMinExpressionInt MinExp(Expression<Func<T, int?>> selector)
    {
        return ExpressionHelpers.MinExpInt(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMinExpressionLong MinExp(Expression<Func<T, long?>> selector)
    {
        return ExpressionHelpers.MinExpLong(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMinExpressionDouble MinExp(Expression<Func<T, double?>> selector)
    {
        return ExpressionHelpers.MinExpDouble(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMinExpressionDecimal MinExp(Expression<Func<T, decimal?>> selector)
    {
        return ExpressionHelpers.MinExpDecimal(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMinExpressionDateTime MinExp(Expression<Func<T, DateTime?>> selector)
    {
        return ExpressionHelpers.MinExpDateTime(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMaxExpressionString MaxExp(Expression<Func<T, string>> selector)
    {
        return ExpressionHelpers.MaxExpString(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMaxExpressionInt MaxExp(Expression<Func<T, int>> selector)
    {
        return ExpressionHelpers.MaxExpInt(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMaxExpressionLong MaxExp(Expression<Func<T, long>> selector)
    {
        return ExpressionHelpers.MaxExpLong(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMaxExpressionDouble MaxExp(Expression<Func<T, double>> selector)
    {
        return ExpressionHelpers.MaxExpDouble(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMaxExpressionDecimal MaxExp(Expression<Func<T, decimal>> selector)
    {
        return ExpressionHelpers.MaxExpDecimal(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMaxExpressionDateTime MaxExp(Expression<Func<T, DateTime>> selector)
    {
        return ExpressionHelpers.MaxExpDateTime(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMaxExpressionInt MaxExp(Expression<Func<T, int?>> selector)
    {
        return ExpressionHelpers.MaxExpInt(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMaxExpressionLong MaxExp(Expression<Func<T, long?>> selector)
    {
        return ExpressionHelpers.MaxExpLong(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMaxExpressionDouble MaxExp(Expression<Func<T, double?>> selector)
    {
        return ExpressionHelpers.MaxExpDouble(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMaxExpressionDecimal MaxExp(Expression<Func<T, decimal?>> selector)
    {
        return ExpressionHelpers.MaxExpDecimal(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMaxExpressionDateTime MaxExp(Expression<Func<T, DateTime?>> selector)
    {
        return ExpressionHelpers.MaxExpDateTime(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlCountExpressionGuid CountExp(Expression<Func<T, Guid>> selector)
    {
        return ExpressionHelpers.CountExpGuid(_nameProvider.GetName(this, selector));
    }
    
    public override DvlSqlCountExpressionInt CountExp(Expression<Func<T, int>> selector)
    {
        return ExpressionHelpers.CountExpInt(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlCountExpressionLong CountExp(Expression<Func<T, long>> selector)
    {
        return ExpressionHelpers.CountExpLong(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlCountExpressionDouble CountExp(Expression<Func<T, double>> selector)
    {
        return ExpressionHelpers.CountExpDouble(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlCountExpressionDecimal CountExp(Expression<Func<T, decimal>> selector)
    {
        return ExpressionHelpers.CountExpDecimal(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlCountExpressionDateTime CountExp(Expression<Func<T, DateTime>> selector)
    {
        return ExpressionHelpers.CountExpDateTime(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlCountExpressionGuid CountExp(Expression<Func<T, Guid?>> selector)
    {
        return ExpressionHelpers.CountExpGuid(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlCountExpressionInt CountExp(Expression<Func<T, int?>> selector)
    {
        return ExpressionHelpers.CountExpInt(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlCountExpressionLong CountExp(Expression<Func<T, long?>> selector)
    {
        return ExpressionHelpers.CountExpLong(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlCountExpressionDouble CountExp(Expression<Func<T, double?>> selector)
    {
        return ExpressionHelpers.CountExpDouble(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlCountExpressionDecimal CountExp(Expression<Func<T, decimal?>> selector)
    {
        return ExpressionHelpers.CountExpDecimal(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlCountExpressionDateTime CountExp(Expression<Func<T, DateTime?>> selector)
    {
        return ExpressionHelpers.CountExpDateTime(_nameProvider.GetName(this, selector));
    }

    #endregion

    public override DvlSqlMemberExpressionInt MemberExp(Expression<Func<T, int>> selector)
    {
        return ExpressionHelpers.MemberExpInt(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMemberExpressionLong MemberExp(Expression<Func<T, long>> selector)
    {
        return ExpressionHelpers.MemberExpLong(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMemberExpressionString MemberExp(Expression<Func<T, string>> selector)
    {
        return ExpressionHelpers.MemberExpString(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMemberExpressionGuid MemberExp(Expression<Func<T, Guid>> selector)
    {
        return ExpressionHelpers.MemberExpGuid(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMemberExpressionDouble MemberExp(Expression<Func<T, double>> selector)
    {
        return ExpressionHelpers.MemberExpDouble(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMemberExpressionBool MemberExp(Expression<Func<T, bool>> selector)
    {
        return ExpressionHelpers.MemberExpBool(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMemberExpressionByte MemberExp(Expression<Func<T, byte>> selector)
    {
        return ExpressionHelpers.MemberExpByte(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMemberExpressionDateTime MemberExp(Expression<Func<T, DateTime>> selector)
    {
        return ExpressionHelpers.MemberExpDateTime(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMemberExpressionGuid MemberExp(Expression<Func<T, Guid?>> selector)
    {
        return ExpressionHelpers.MemberExpGuid(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMemberExpressionInt MemberExp(Expression<Func<T, int?>> selector)
    {
        return ExpressionHelpers.MemberExpInt(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMemberExpressionLong MemberExp(Expression<Func<T, long?>> selector)
    {
        return ExpressionHelpers.MemberExpLong(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMemberExpressionDouble MemberExp(Expression<Func<T, double?>> selector)
    {
        return ExpressionHelpers.MemberExpDouble(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMemberExpressionBool MemberExp(Expression<Func<T, bool?>> selector)
    {
        return ExpressionHelpers.MemberExpBool(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMemberExpressionByte MemberExp(Expression<Func<T, byte?>> selector)
    {
        return ExpressionHelpers.MemberExpByte(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlMemberExpressionDateTime MemberExp(Expression<Func<T, DateTime?>> selector)
    {
        return ExpressionHelpers.MemberExpDateTime(_nameProvider.GetName(this, selector));
    }

    public override DvlSqlBinaryExpression IsNullExp<TValue>(Expression<Func<T, TValue>> selector)
    {
        return ExpressionHelpers.IsNullExp(ExpressionHelpers.ConstantExpCol(_nameProvider.GetName(this, selector)));
    }

    public override DvlSqlBinaryExpression IsNotNullExp<TValue>(Expression<Func<T, TValue>> selector)
    {
        return ExpressionHelpers.IsNotNullExp(
            ExpressionHelpers.ConstantExpCol(_nameProvider.GetName(this, selector)));
    }

    public override DvlSqlBinaryExpression IsTrueExp(Expression<Func<T, bool>> selector)
    {
        return MemberExp(selector) == ExpressionHelpers.ConstantExp(true);
    }

    public override DvlSqlBinaryExpression IsFalseExp(Expression<Func<T, bool>> selector)
    {
        return MemberExp(selector) == ExpressionHelpers.ConstantExp(false);
    }

    public override DvlSqlBinaryExpression InExp<TValue>(Expression<Func<T, TValue>> selector, params TValue[] values)
    {
        return ExpressionHelpers.InExp(_nameProvider.GetName(this, selector),
            values.Select(v => ExpressionHelpers.ConstantExp(v)).ToArray<DvlSqlExpression>());
    }
}