using System.Linq.Expressions;
using System.Reflection;
using DvlSql.Expressions;
using DvlSql.Orm.Extensions;
using static DvlSql.Extensions.SqlType;
using static DvlSql.ExpressionHelpers;

namespace DvlSql.Orm.Implementation;

internal class DbSetCacheUpdateableSettable<T> : DbSetCacheUpdateableBase<T>, IUpdateSettable<T>
    where T : DvlSqlEntityBase
{
    private readonly DvlSqlBinaryExpression _dvlSqlBinaryExpression;

    public DbSetCacheUpdateableSettable(DvlSqlBinaryExpression dvlSqlBinaryExpression,
        IDvlSql dvlSql,
        IDvlSqlCache dvlSqlCache,
        INameProvider nameProvider,
        DvlSqlDbContextOptions options,
        IDtoMapper dtoMapper) : base(dvlSql, dvlSqlCache, nameProvider, options, dtoMapper)
    {
        _dvlSqlBinaryExpression = dvlSqlBinaryExpression;
    }

    public DbSetCacheUpdateableSettable(T value,
        IDvlSql dvlSql,
        IDvlSqlCache dvlSqlCache,
        INameProvider nameProvider,
        DvlSqlDbContextOptions options,
        IDtoMapper dtoMapper) : base(dvlSql, dvlSqlCache, nameProvider, options, dtoMapper)
    {
        var primaryKeyProp = EntityRelationshipHelper.GetPrimaryKeyProperty<T>(Options.PrimaryKeyPattern);
        _dvlSqlBinaryExpression =
            primaryKeyProp.GetValue(value) switch
            {
                string val => ConstantExpCol(NameProvider.GetPrimitiveMemberName(primaryKeyProp)) == val,
                int val => ConstantExpCol(NameProvider.GetPrimitiveMemberName(primaryKeyProp)) == val,
                long val => ConstantExpCol(NameProvider.GetPrimitiveMemberName(primaryKeyProp)) == val,
                Guid val => ConstantExpCol(NameProvider.GetPrimitiveMemberName(primaryKeyProp)) == val,
                _ => throw new InvalidOperationException(
                    $"The primary key property {primaryKeyProp.Name} is not supported.")
            };
    }

    public IUpdateSettable<T> Set<TVal>(Expression<Func<T, TVal>> selector, TVal value)
    {
        _dvlSqlBinaryExpression.Parameters.Add(Param(NameProvider.GetPrimitiveMemberName(selector), value));
        return this;
    }

    public void Set<TVal>(PropertyInfo prop, TVal value)
    {
        _dvlSqlBinaryExpression.Parameters.Add(Param(NameProvider.GetPrimitiveMemberName(prop), value));
    }

    public async Task<List<object>> ExecuteAsync(IDvlSqlConnection? dvlSqlConnection = null, int? timeout = null,
        CancellationToken cancellationToken = default)
    {
        bool needToCommit = false;
        if (dvlSqlConnection == null)
        {
            dvlSqlConnection = await DvlSql.BeginTransactionAsync(cancellationToken);
            needToCommit = true;
        }

        try
        {
            var updateSettable = DvlSql.Update(DvlSqlCache.GetTableName(typeof(T)));
            var updateable = (IUpdateable)_dvlSqlBinaryExpression
                .Parameters
                .Skip(1)
                .Aggregate(updateSettable, (up, p) => up.Set(p));

            var result = await updateable
                .Where(_dvlSqlBinaryExpression, _dvlSqlBinaryExpression.Parameters[0])
                .ExecuteAsync(timeout, cancellationToken: cancellationToken);

            if (needToCommit)
                await DvlSql.SetConnection(dvlSqlConnection)
                    .CommitAsync(cancellationToken);

            return [result];
        }
        catch
        {
            if (needToCommit)
                await DvlSql.SetConnection(dvlSqlConnection)
                    .RollbackAsync(cancellationToken);

            throw;
        }
    }
}