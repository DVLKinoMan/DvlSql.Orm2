using System.Linq.Expressions;
using System.Reflection;
using DvlSql.Expressions;
using DvlSql.Orm.Extensions;
using static DvlSql.Extensions.SqlType;
using static DvlSql.ExpressionHelpers;

namespace DvlSql.Orm.Implementation;

internal class DbSetCacheUpdateableSettable<TEntity> : DbSetCacheUpdateableBase<TEntity>, IUpdateSettable<TEntity>
    where TEntity : DvlSqlEntityBase
{
    private readonly DvlSqlBinaryExpression _dvlSqlBinaryExpression;
    private readonly DvlEntityWrapper<TEntity>? _entityWrapper;

    public DbSetCacheUpdateableSettable(DvlSqlBinaryExpression dvlSqlBinaryExpression,
        IDvlSql dvlSql,
        IDvlSqlCache dvlSqlCache,
        INameProvider nameProvider,
        DvlSqlDbContextOptions options,
        IDtoMapper dtoMapper,
        DvlEntityWrapper<TEntity>? dvlEntityWrapper = null) : base(dvlSql, dvlSqlCache, nameProvider, options, dtoMapper)
    {
        _dvlSqlBinaryExpression = dvlSqlBinaryExpression;
        _entityWrapper = dvlEntityWrapper;
    }

    public DbSetCacheUpdateableSettable(TEntity value,
        IDvlSql dvlSql,
        IDvlSqlCache dvlSqlCache,
        INameProvider nameProvider,
        DvlSqlDbContextOptions options,
        IDtoMapper dtoMapper) : base(dvlSql, dvlSqlCache, nameProvider, options, dtoMapper)
    {
        var primaryKeyProp = EntityRelationshipHelper.GetPrimaryKeyProperty<TEntity>(Options.PrimaryKeyPattern);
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

    public IUpdateSettable<TEntity> Set<TVal>(Expression<Func<TEntity, TVal>> selector, TVal value)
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
            var updateSettable = DvlSql.Update(FromExp(DvlSqlCache.GetTableName<TEntity>(),
                _entityWrapper is not null ? NameProvider.GetName(_entityWrapper) : null));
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