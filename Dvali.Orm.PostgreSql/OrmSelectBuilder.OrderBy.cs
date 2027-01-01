using System.Reflection;
using Dvali.Orm.Extensions;
using DvlSql.Expressions;
using ExpressionHelpers = DvlSql.ExpressionHelpers;

namespace Dvali.Orm.PostgreSql;

internal partial class OrmSelectBuilder<TEntity>
{
    /// <summary>
    /// Creates the query and orders it by property paths, for example "Country/Name".
    /// </summary>
    public IEntitySkipTakable<TEntity> GetOrderedExecutable(List<DvlOrderBy>? orderBy,
        Func<IOrmFilterVisitor<TEntity>, IEntitySkipTakable<TEntity>> getExecutable)
    {
        // Ordering can add joins, so it must be resolved before the query is created
        var columns = GetOrderByColumns(orderBy);

        // The query state is kept between reads, so the previous ordering must be removed
        var executable = getExecutable(this).ClearOrdering();

        foreach (var (column, ordering) in columns)
        {
            // The type does not matter, only the name is used for ordering
            var member = ExpressionHelpers.MemberExpInt(column);
            executable = ordering == Ordering.ASC
                ? executable.OrderBy(member)
                : executable.OrderByDescending(member);
        }

        return executable;
    }

    private List<(string column, Ordering ordering)> GetOrderByColumns(List<DvlOrderBy>? orderBy)
    {
        List<(string column, Ordering ordering)> columns = [];

        foreach (var (columnName, direction) in orderBy ?? [])
        {
            if (string.IsNullOrWhiteSpace(columnName))
                throw new ArgumentException("Column name of OrderBy is empty", nameof(orderBy));

            var ordering = direction switch
            {
                DvlOrderDirection.Asc => Ordering.ASC,
                DvlOrderDirection.Desc => Ordering.DESC,
                _ => throw new ArgumentOutOfRangeException(nameof(orderBy), direction, "Unknown order direction")
            };

            Add(GetOrderByColumn(columnName.Split('/'), ordering), ordering);
        }

        // The primary key makes the order of equal rows stable between pages
        if (GetPrimaryKey() is { } primaryKey)
            Add(_nameProvider.GetName(_entityWrapper.GetStruct(), primaryKey), Ordering.ASC);

        return columns;

        // SQL Server does not allow the same column twice in ORDER BY
        void Add(string column, Ordering ordering)
        {
            if (columns.All(c => c.column != column))
                columns.Add((column, ordering));
        }
    }

    private string GetOrderByColumn(string[] propertyNames, Ordering ordering)
    {
        var (entityWrapper, property) = AddJoin(propertyNames);
        if (property.IsIgnored())
            throw new InvalidOperationException($"Can not order by ignored property: {property.Name}");

        var column = _nameProvider.GetName(entityWrapper, property);
        if (propertyNames.Length < 2)
            return column;

        // Rows are grouped by the root entity, so columns of related entities must be aggregated.
        // MIN and MAX do not support every type
        var type = property.GetRealType();
        if (type == typeof(bool))
            column = $"CAST({column} AS int)";
        else if (type == typeof(Guid))
            column = $"CAST({column} AS text)";

        return ordering == Ordering.ASC ? ExpressionHelpers.MinExp(column) : ExpressionHelpers.MaxExp(column);
    }

    private static PropertyInfo? GetPrimaryKey()
    {
        try
        {
            return EntityRelationshipHelper.GetPrimaryKeyProperty<TEntity>();
        }
        catch (InvalidOperationException)
        {
            return null;
        }
    }
}

internal static class OrmFilterVisitorExtensions
{
    /// <summary>
    /// Applies the ordering of a query list. Custom visitors are responsible for their own ordering.
    /// </summary>
    public static IEntitySkipTakable<TEntity> GetOrderedExecutable<TEntity>(this IOrmFilterVisitor<TEntity> visitor,
        List<DvlOrderBy>? orderBy, Func<IOrmFilterVisitor<TEntity>, IEntitySkipTakable<TEntity>> getExecutable)
        where TEntity : DvlSqlEntityBase =>
        visitor is OrmSelectBuilder<TEntity> builder
            ? builder.GetOrderedExecutable(orderBy, getExecutable)
            : getExecutable(visitor);
}
