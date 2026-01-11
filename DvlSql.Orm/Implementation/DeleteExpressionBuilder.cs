using System.Exts;
using System.Reflection;
using DvlSql.Expressions;
using DvlSql.Orm.Extensions;
using static DvlSql.Extensions.DataReader;
using static DvlSql.ExpressionHelpers;

namespace DvlSql.Orm.Implementation;

internal class DeleteExpressionBuilder<T>(
    IDvlSql dvlSql,
    IDvlSqlCache dvlSqlCache,
    INameProvider nameProvider,
    IDtoMapper dtoMapper,
    DvlSqlDbContextOptions dbContextOptions,
    DvlEntityWrapper<T>? entityWrapper = null)
    : IDeleteExpressionBuilder<T>
    where T : DvlSqlEntityBase
{
    private readonly IDvlSql _dvlSql = dvlSql;
    private readonly IDvlSqlCache _dvlSqlCache = dvlSqlCache;
    private readonly INameProvider _nameProvider = nameProvider;
    private readonly IDtoMapper _dtoMapper = dtoMapper;

    private readonly PropertyInfo _primaryKeyProp =
        EntityRelationshipHelper.GetPrimaryKeyProperty<T>(dbContextOptions.PrimaryKeyPattern);

    private readonly string _primaryKeyPropName =
        EntityRelationshipHelper.GetPrimaryKeyProperty<T>(dbContextOptions.PrimaryKeyPattern) is { } primProp
            ? entityWrapper is not null
                ? $"{nameProvider.GetName(entityWrapper)}.{nameProvider.GetPrimitiveMemberName(primProp)}"
                : nameProvider.GetPrimitiveMemberName(primProp)
            : throw new InvalidOperationException("Primary key property not found");

    public List<T> Values { get; private set; } = [];
    public List<object> DtoValues { get; private set; } = [];

    public DvlSqlBinaryExpression WhereExpression { get; private set; } = EmptyExp();

    public void VisitWhere(DvlSqlBinaryExpression binaryExpression)
    {
        WhereExpression = binaryExpression;
    }

    public void VisitDelete(T value)
    {
        Values = [value];
        WhereExpression &= InExp(_primaryKeyPropName,
            value.AsEnumerable()
                .Select(v => ConstantExp(_primaryKeyProp.GetValue(v)))
                .ToArray<DvlSqlExpression>());
    }

    public void VisitDeleteRange(IEnumerable<T> values)
    {
        Values = values.ToList();
        var vals = Values
            .Select(v => ConstantExp(_primaryKeyProp.GetValue(v)))
            .ToArray<DvlSqlExpression>();
        if (vals.Length == 0)
            return;
        WhereExpression &= InExp(_primaryKeyPropName, vals);
    }

    public void VisitDelete<TDto>(TDto value) where TDto : DvlCommandDtoBase<T>
    {
        Values = [_dtoMapper.MapToEntity<TDto, T>(value)];
        var dtoPrimaryKeyProp = _dvlSqlCache.GetDtoProperty<TDto>(_primaryKeyProp);
        WhereExpression &= InExp(_primaryKeyPropName,
            value.AsEnumerable()
                .Select(v => ConstantExp(dtoPrimaryKeyProp.GetValue(v)))
                .ToArray<DvlSqlExpression>());
    }

    public void VisitDeleteRange<TDto>(IEnumerable<TDto> values) where TDto : DvlCommandDtoBase<T>
    {
        Values = values.Select(v => _dtoMapper.MapToEntity<TDto, T>(v)).ToList();
        var vals = Values
            .Select(v => ConstantExp(_primaryKeyProp.GetValue(v)))
            .ToArray<DvlSqlExpression>();
        if (vals.Length == 0)
            return;
        WhereExpression &= InExp(_primaryKeyPropName, vals);
    }

    public void VisitWhere(IEnumerable<object> keys)
    {
        var keysExp = keys.Select(v => ConstantExp(v)).ToArray<DvlSqlExpression>();
        if (keysExp.Length == 0)
            return;
        WhereExpression &= InExp(_primaryKeyPropName, keysExp);
    }

    public void VisitWhere(PropertyInfo prop, IEnumerable<object> keys)
    {
        var keysExp = keys.Select(v => ConstantExp(v)).ToArray<DvlSqlExpression>();
        if (keysExp.Length == 0)
            return;
        WhereExpression &= InExp(_nameProvider.GetPrimitiveMemberName(prop), keysExp);
    }

    public void SetValues(List<T> values)
    {
        Values = values;
    }

    public void SetDtoValues(List<object> values)
    {
        DtoValues = values;
    }

    /// <summary>
    /// Executes delete and returns primary keys
    /// </summary>
    /// <param name="connection"></param>
    /// <param name="timeout"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<List<object>> ExecuteAsync(IDvlSqlConnection connection,
        int? timeout = default,
        CancellationToken cancellationToken = default)
    {
        if (WhereExpression is DvlSqlBinaryEmptyExpression)
            return [];

        return await _dvlSql.SetConnection(connection)
            .DeleteFrom(FromExp(_dvlSqlCache.GetTableName<T>(),
                entityWrapper is not null ? _nameProvider.GetName(entityWrapper) : _dvlSqlCache.GetTableName(typeof(T))))
            .Output(AsList(r => r[nameProvider.GetPrimitiveMemberName(_primaryKeyProp)]),
                $"{_nameProvider.DeletedName}{nameProvider.GetPrimitiveMemberName(_primaryKeyProp)}")
            .Where(WhereExpression, WhereExpression.Parameters)
            .ExecuteAsync(timeout, cancellationToken);
    }

    public void Dispose()
    {
        Values.Clear();
        DtoValues.Clear();
        WhereExpression = EmptyExp();
    }
}