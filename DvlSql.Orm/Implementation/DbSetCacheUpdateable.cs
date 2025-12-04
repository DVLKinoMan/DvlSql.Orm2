using System.Linq.Expressions;
using DvlSql.Expressions;
using DvlSql.Orm.Extensions;
using static DvlSql.ExpressionHelpers;

namespace DvlSql.Orm.Implementation;

internal class DbSetCacheUpdateable<T> : DbSetCacheUpdateableBase<T>, IUpdateIncludeExecutable<T>
    where T : DvlSqlEntityBase
{
    protected readonly IEnumerable<T> NewValues;

    private readonly IIncludable<T> _includable;

    // private readonly List<IAddRemoveExecutable> _addRemoveExecutables = [];
    private readonly DvlEntityWrapper<T> _entityWrapper;

    public DbSetCacheUpdateable(IDvlSql dvlSql,
        IDvlSqlCache dvlSqlCache,
        INameProvider nameProvider,
        IEnumerable<T> newValues,
        IIncludable<T> includable,
        DvlEntityWrapper<T> dvlEntityWrapper,
        DvlSqlDbContextOptions options,
        IDtoMapper dtoMapper) : base(dvlSql, dvlSqlCache, nameProvider, options, dtoMapper)
    {
        NewValues = newValues;
        _includable = includable;
        _entityWrapper = dvlEntityWrapper;
    }

    public async Task<List<object>> ExecuteAsync(IDvlSqlConnection? dvlSqlConnection = null, int? timeout = null,
        CancellationToken cancellationToken = default)
    {
        var primaryKeyProp = EntityRelationshipHelper.GetPrimaryKeyProperty<T>(Options.PrimaryKeyPattern);

        var oldValues = await _includable
            .Where(GetBinaryExpression())
            .ToListAsync(timeout, token: cancellationToken);

        bool needToCommit = false;
        if (dvlSqlConnection == null)
        {
            dvlSqlConnection = await DvlSql.BeginTransactionAsync(cancellationToken);
            needToCommit = true;
        }

        List<object> result;
        try
        {
            result = [];
            foreach (var executable in GetExecutableIncludes(NewValues.ToList(), oldValues!,
                         _includable.GetRootIncludes()))
                result.AddRange(await executable.ExecuteAsync(dvlSqlConnection, timeout, cancellationToken));

            if (needToCommit)
                await DvlSql.SetConnection(dvlSqlConnection)
                    .CommitAsync(cancellationToken);
        }
        catch
        {
            if (needToCommit)
                await DvlSql.SetConnection(dvlSqlConnection)
                    .RollbackAsync(cancellationToken);

            throw;
        }

        return result;

        DvlSqlBinaryExpression GetBinaryExpression() =>
            primaryKeyProp.PropertyType switch
            {
                { } t when t == typeof(string) => InExp(
                    $"{NameProvider.GetName(_entityWrapper)}.{NameProvider.GetPrimitiveMemberName(primaryKeyProp)}",
                    NewValues.Select(val => ConstantExp(primaryKeyProp.GetValue(val))).ToArray()),
                { } t when t == typeof(int) => InExp(
                    $"{NameProvider.GetName(_entityWrapper)}.{NameProvider.GetPrimitiveMemberName(primaryKeyProp)}",
                    NewValues.Select(val => ConstantExp(primaryKeyProp.GetValue(val))).ToArray()),
                { } t when t == typeof(long) => InExp(
                    $"{NameProvider.GetName(_entityWrapper)}.{NameProvider.GetPrimitiveMemberName(primaryKeyProp)}",
                    NewValues.Select(val => ConstantExp(primaryKeyProp.GetValue(val))).ToArray()),
                { } t when t == typeof(Guid) => InExp(
                    $"{NameProvider.GetName(_entityWrapper)}.{NameProvider.GetPrimitiveMemberName(primaryKeyProp)}",
                    NewValues.Select(val => ConstantExp(primaryKeyProp.GetValue(val))).ToArray()),
                _ => throw new InvalidOperationException(
                    $"The primary key property {primaryKeyProp.Name} is not supported.")
            };
    }

    public IUpdateThenIncludeExecutable<T, TThen> Include<TThen>(Expression<Func<T, TThen>> propertyExpression)
        where TThen : DvlSqlEntityBase
    {
        DateTime? dat = new DateTime();
        DateTime k = dat.Value;
        var include = _includable.Include(propertyExpression);
        return new UpdateThenIncludeExecutable<T, TThen>(DvlSql, DvlSqlCache, NameProvider, NewValues, include,
            _entityWrapper,
            Options, DtoMapper);
    }

    public IUpdateThenIncludeExecutable<T, TThen> Include<TThen>(Expression<Func<T, TThen>> propertyExpression,
        params Expression<Func<TThen, DvlSqlEntityBase>>[] removeProperties) where TThen : DvlSqlEntityBase
    {
        throw new NotImplementedException();
    }

    public IUpdateThenIncludeExecutable<T, TThen> Include<TThen>(
        Expression<Func<T, IEnumerable<TThen>>> propertyExpression) where TThen : DvlSqlEntityBase
    {
        var include = _includable.Include(propertyExpression);
        return new UpdateThenIncludeExecutable<T, TThen>(DvlSql, DvlSqlCache, NameProvider, NewValues, include,
            _entityWrapper,
            Options, DtoMapper);
    }

    public IUpdateThenIncludeExecutable<T, TThen> Include<TThen>(
        Expression<Func<T, IEnumerable<TThen>>> propertyExpression,
        params Expression<Func<TThen, DvlSqlEntityBase>>[] removeProperties) where TThen : DvlSqlEntityBase
    {
        throw new NotImplementedException();
    }
}

internal class UpdateThenIncludeExecutable<T1, T2>(
    IDvlSql dvlSql,
    IDvlSqlCache dvlSqlCache,
    INameProvider nameProvider,
    IEnumerable<T1> newValues,
    IThenIncludable<T1, T2> thenIncludable,
    DvlEntityWrapper<T1> dvlEntityWrapper,
    DvlSqlDbContextOptions options,
    IDtoMapper dtoMapper
) : DbSetCacheUpdateable<T1>(dvlSql, dvlSqlCache, nameProvider, newValues, thenIncludable, dvlEntityWrapper, options,
        dtoMapper),
    IUpdateThenIncludeExecutable<T1, T2>
    where T1 : DvlSqlEntityBase
    where T2 : DvlSqlEntityBase
{
    public IUpdateThenIncludeExecutable<T1, TThen> ThenInclude<TThen>(Expression<Func<T2, TThen>> propertyExpression)
        where TThen : DvlSqlEntityBase
    {
        var thenInclude = thenIncludable.ThenInclude(propertyExpression);
        return new UpdateThenIncludeExecutable<T1, TThen>(DvlSql, DvlSqlCache, NameProvider, NewValues, thenInclude,
            dvlEntityWrapper, Options, DtoMapper);
    }

    public IUpdateThenIncludeExecutable<T1, TThen> ThenInclude<TThen>(Expression<Func<T2, TThen>> propertyExpression,
        params Expression<Func<TThen, DvlSqlEntityBase>>[] removeProperties) where TThen : DvlSqlEntityBase
    {
        throw new NotImplementedException();
    }

    public IUpdateThenIncludeExecutable<T1, TThen> ThenInclude<TThen>(
        Expression<Func<T2, IEnumerable<TThen>>> propertyExpression) where TThen : DvlSqlEntityBase
    {
        var thenInclude = thenIncludable.ThenInclude(propertyExpression);
        return new UpdateThenIncludeExecutable<T1, TThen>(DvlSql, DvlSqlCache, NameProvider, NewValues, thenInclude,
            dvlEntityWrapper, Options, DtoMapper);
    }

    public IUpdateThenIncludeExecutable<T1, TThen> ThenInclude<TThen>(
        Expression<Func<T2, IEnumerable<TThen>>> propertyExpression,
        params Expression<Func<TThen, DvlSqlEntityBase>>[] removeProperties) where TThen : DvlSqlEntityBase
    {
        throw new NotImplementedException();
    }
}