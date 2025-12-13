using System.Linq.Expressions;
using DvlSql.Expressions;
using DvlSql.Orm.Extensions;
using static DvlSql.ExpressionHelpers;

namespace DvlSql.Orm.Implementation;

internal class DbSetCacheDtoUpdateable<TDto, T>(
    IDvlSql dvlSql,
    IDvlSqlCache dvlSqlCache,
    INameProvider nameProvider,
    IEnumerable<TDto> newValues,
    IIncludable<T> includable,
    DvlEntityWrapper<T> dvlEntityWrapper,
    DvlSqlDbContextOptions options,
    IDtoMapper dtoMapper)
    : DbSetCacheDtoUpdateableBase<TDto, T>(dvlSql, dvlSqlCache, nameProvider, options, dtoMapper),
        IUpdateIncludeExecutable<T>
    where TDto : DvlDtoBase<T>
    where T : DvlSqlEntityBase
{
    protected readonly IEnumerable<TDto> NewValues = newValues;

    // private readonly List<IAddRemoveExecutable> _addRemoveExecutables = [];

    public async Task<List<object>> ExecuteAsync(IDvlSqlConnection? dvlSqlConnection = null, int? timeout = default,
        CancellationToken cancellationToken = default)
    {
        var primaryKeyProp = EntityRelationshipHelper.GetPrimaryKeyProperty<T>(Options.PrimaryKeyPattern);
        var dtoPrimaryKeyProp = DtoMapper.GetDtoPropertyForEntityProperty(typeof(TDto), primaryKeyProp)
                                ?? throw new InvalidOperationException(
                                    $"Couldn't find Primary Key Property in dto: {typeof(TDto).Name}");

        var oldValues = await includable
            .Where(GetBinaryExpression())
            .ToListAsync<TDto>(timeout, token: cancellationToken);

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
                         includable.GetRootIncludes()))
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
                    $"{NameProvider.GetName(dvlEntityWrapper)}.{NameProvider.GetPrimitiveMemberName(primaryKeyProp)}",
                    NewValues.Select(val => ConstantExp(dtoPrimaryKeyProp.GetValue(val))).ToArray()),
                { } t when t == typeof(int) => InExp(
                    $"{NameProvider.GetName(dvlEntityWrapper)}.{NameProvider.GetPrimitiveMemberName(primaryKeyProp)}",
                    NewValues.Select(val => ConstantExp(dtoPrimaryKeyProp.GetValue(val))).ToArray()),
                { } t when t == typeof(long) => InExp(
                    $"{NameProvider.GetName(dvlEntityWrapper)}.{NameProvider.GetPrimitiveMemberName(primaryKeyProp)}",
                    NewValues.Select(val => ConstantExp(dtoPrimaryKeyProp.GetValue(val))).ToArray()),
                { } t when t == typeof(Guid) => InExp(
                    $"{NameProvider.GetName(dvlEntityWrapper)}.{NameProvider.GetPrimitiveMemberName(primaryKeyProp)}",
                    NewValues.Select(val => ConstantExp(dtoPrimaryKeyProp.GetValue(val))).ToArray()),
                _ => throw new InvalidOperationException(
                    $"The primary key property {primaryKeyProp.Name} is not supported.")
            };
    }

    public IUpdateThenIncludeExecutable<T, TThen> Include<TThen>(Expression<Func<T, TThen>> propertyExpression)
        where TThen : DvlSqlEntityBase
    {
        var include = includable.Include(propertyExpression);
        return new DtoUpdateThenIncludeExecutable<TDto, T, TThen>(DvlSql, DvlSqlCache, NameProvider, NewValues, include,
            dvlEntityWrapper,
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
        var include = includable.Include(propertyExpression);
        return new DtoUpdateThenIncludeExecutable<TDto, T, TThen>(DvlSql, DvlSqlCache, NameProvider, NewValues, include,
            dvlEntityWrapper,
            Options, DtoMapper);
    }

    public IUpdateThenIncludeExecutable<T, TThen> Include<TThen>(
        Expression<Func<T, IEnumerable<TThen>>> propertyExpression,
        params Expression<Func<TThen, DvlSqlEntityBase>>[] removeProperties) where TThen : DvlSqlEntityBase
    {
        throw new NotImplementedException();
    }
}

internal class DtoUpdateThenIncludeExecutable<TDto, T1, T2>(
    IDvlSql dvlSql,
    IDvlSqlCache dvlSqlCache,
    INameProvider nameProvider,
    IEnumerable<TDto> newValues,
    IThenIncludable<T1, T2> thenIncludable,
    DvlEntityWrapper<T1> dvlEntityWrapper,
    DvlSqlDbContextOptions options,
    IDtoMapper dtoMapper
) : DbSetCacheDtoUpdateable<TDto, T1>(dvlSql, dvlSqlCache, nameProvider, newValues, thenIncludable, dvlEntityWrapper,
        options,
        dtoMapper),
    IUpdateThenIncludeExecutable<T1, T2>
    where TDto : DvlDtoBase<T1>
    where T1 : DvlSqlEntityBase
    where T2 : DvlSqlEntityBase
{
    public IUpdateThenIncludeExecutable<T1, TThen> ThenInclude<TThen>(Expression<Func<T2, TThen>> propertyExpression)
        where TThen : DvlSqlEntityBase
    {
        var thenInclude = thenIncludable.ThenInclude(propertyExpression);
        return new DtoUpdateThenIncludeExecutable<TDto, T1, TThen>(DvlSql, DvlSqlCache, NameProvider, NewValues,
            thenInclude,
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
        return new DtoUpdateThenIncludeExecutable<TDto, T1, TThen>(DvlSql, DvlSqlCache, NameProvider, NewValues,
            thenInclude,
            dvlEntityWrapper, Options, DtoMapper);
    }

    public IUpdateThenIncludeExecutable<T1, TThen> ThenInclude<TThen>(
        Expression<Func<T2, IEnumerable<TThen>>> propertyExpression,
        params Expression<Func<TThen, DvlSqlEntityBase>>[] removeProperties) where TThen : DvlSqlEntityBase
    {
        throw new NotImplementedException();
    }
}