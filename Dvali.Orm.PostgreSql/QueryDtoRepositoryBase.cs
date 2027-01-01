using System.Reflection;
using DvlSql.Expressions;

namespace Dvali.Orm.PostgreSql;

public class QueryDtoRepositoryBase<TDto, TEntity>(DvlSqlDbContext context, IOrmFilterVisitor<TEntity> ormFilterVisitor)
    : IQueryDtoRepository<TDto, TEntity>
    where TDto : DvlQueryDtoBase<TEntity>
    where TEntity : DvlSqlEntityBase
{
    protected readonly DvlSqlDbContext Context = context;

    public async Task<List<TDto>> GetByQueryListAsync(DvlQueryList query)
    {
        var binaryExp = query.Filter.Accept(ormFilterVisitor);

        if (query.Includes.Count != 0)
            return await ormFilterVisitor.GetOrderedExecutable(query.OrderBy, v => v.GetExecutable(binaryExp, query.Includes))
                .Skip(query.PageIndex * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync<TDto>();

        var dtoType = typeof(TDto);

        var implementsInterface =
            typeof(IQueryIncludable<TEntity>).IsAssignableFrom(dtoType);

        if (implementsInterface)
        {
            var prop = dtoType.GetProperty(
                nameof(IQueryIncludable<DvlSqlEntityBase>.QueryGroupedIncludesFunc),
                BindingFlags.Public | BindingFlags.Static);

            if (prop is null || prop.PropertyType != typeof(Func<IIncludeGrouping<TEntity>, IIncludeGrouping<TEntity>>))
                throw new InvalidOperationException(
                    $"Dto {dtoType.Name} must define public static Func {nameof(IQueryIncludable<DvlSqlEntityBase>.QueryIncludesFunc)} {{ get; }}");

            var includeFunc = (Func<IIncludeGrouping<TEntity>, IIncludeGrouping<TEntity>>)prop.GetValue(null)!;

            return await ormFilterVisitor.GetOrderedExecutable(query.OrderBy, v => v.GetExecutable(binaryExp, includeFunc))
                .Skip(query.PageIndex * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync<TDto>();
        }

        return await ormFilterVisitor.GetOrderedExecutable(query.OrderBy, v => v.GetExecutable(binaryExp))
            .Skip(query.PageIndex * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync<TDto>();
    }
}

public class QueryDtoRepositoryBase<TDto, TEntity, TId>(
    DvlSqlDbContext context,
    IOrmFilterVisitor<TEntity> ormFilterVisitor)
    : QueryDtoRepositoryBase<TDto, TEntity>(context, ormFilterVisitor),
        IQueryDtoRepository<TDto, TEntity, TId>
    where TDto : DvlQueryDtoBase<TEntity>
    where TEntity : DvlSqlEntityBase<TId>
{
    public async Task<TDto> GetByIdAsync(TId id, bool withIncludes = false)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        if (!withIncludes)
            return await dbSet.As(out var set)
                .Where(GetBinaryExpression(set))
                .FirstAsync<TDto>();

        var dtoType = typeof(TDto);

        var implementsInterface =
            typeof(IQueryIncludable<TEntity>).IsAssignableFrom(dtoType);

        if (implementsInterface)
        {
            var prop = dtoType.GetProperty(
                nameof(IQueryIncludable<DvlSqlEntityBase>.QueryIncludesFunc),
                BindingFlags.Public | BindingFlags.Static);

            if (prop is null || prop.PropertyType != typeof(Func<IIncludable<TEntity>, IIncludable<TEntity>>))
                throw new InvalidOperationException(
                    $"Dto {dtoType.Name} must define public static Func {nameof(IQueryIncludable<DvlSqlEntityBase>.QueryIncludesFunc)} {{ get; }}");

            var includeFunc = (Func<IIncludable<TEntity>, IIncludable<TEntity>>)prop.GetValue(null)!;

            return await GetByIdAsync(id, includeFunc);
        }

        throw new InvalidOperationException(
            $"Dto {dtoType.Name} does not implement {typeof(IQueryIncludable<>)}");

        DvlSqlBinaryExpression GetBinaryExpression(DvlEntityWrapper<TEntity> entityWrapper)
            => id switch
            {
                int intId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionInt)! == intId,
                string stringId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionString)! == stringId,
                long longId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionLong)! == longId,
                Guid guidId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionGuid)! == guidId,
                _ => throw new NotImplementedException()
            };
    }

    public async Task<TDto> GetByQueryIdAsync(DvlQueryDtoById<TId> query)
    {
        return await GetByIdAsync(query.Id, true);
    }

    public async Task<List<TDto?>> GetByIdsAsync(IEnumerable<TId> ids, bool withIncludes = false)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        if (!withIncludes)
            return await dbSet.As(out var set)
                .Where(set.InExp(p => p.Id, ids.ToArray()))
                .ToListAsync<TDto>();

        var dtoType = typeof(TDto);

        var implementsInterface =
            typeof(IQueryIncludable<TEntity>).IsAssignableFrom(dtoType);

        if (implementsInterface)
        {
            var prop = dtoType.GetProperty(
                nameof(IQueryIncludable<DvlSqlEntityBase>.QueryIncludesFunc),
                BindingFlags.Public | BindingFlags.Static);

            if (prop is null || prop.PropertyType != typeof(Func<IIncludable<TEntity>, IIncludable<TEntity>>))
                throw new InvalidOperationException(
                    $"Dto {dtoType.Name} must define public static Func {nameof(IQueryIncludable<DvlSqlEntityBase>.QueryIncludesFunc)} {{ get; }}");

            var includeFunc = (Func<IIncludable<TEntity>, IIncludable<TEntity>>)prop.GetValue(null)!;

            return await GetByIdsAsync(ids, includeFunc);
        }

        throw new InvalidOperationException(
            $"Dto {dtoType.Name} does not implement {typeof(IQueryIncludable<>)}");
    }

    public async Task<List<TDto?>> GetByQueryIdsAsync(DvlQueryDtoByIds<TId> query)
    {
        return await GetByIdsAsync(query.Ids, true);
    }

    public async Task<TDto?> GetByIdOrDefaultAsync(TId id, bool withIncludes = false)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        if (!withIncludes)
            return await dbSet.As(out var set)
                .Where(GetBinaryExpression(set))
                .FirstOrDefaultAsync<TDto>();

        var dtoType = typeof(TDto);

        var implementsInterface =
            typeof(IQueryIncludable<TEntity>).IsAssignableFrom(dtoType);

        if (implementsInterface)
        {
            var prop = dtoType.GetProperty(
                nameof(IQueryIncludable<DvlSqlEntityBase>.QueryIncludesFunc),
                BindingFlags.Public | BindingFlags.Static);

            if (prop is null || prop.PropertyType != typeof(Func<IIncludable<TEntity>, IIncludable<TEntity>>))
                throw new InvalidOperationException(
                    $"Dto {dtoType.Name} must define public static Func {nameof(IQueryIncludable<DvlSqlEntityBase>.QueryIncludesFunc)} {{ get; }}");

            var includeFunc = (Func<IIncludable<TEntity>, IIncludable<TEntity>>)prop.GetValue(null)!;

            return await GetByIdOrDefaultAsync(id, includeFunc);
        }

        throw new InvalidOperationException(
            $"Dto {dtoType.Name} does not implement {typeof(IQueryIncludable<>)}");

        DvlSqlBinaryExpression GetBinaryExpression(DvlEntityWrapper<TEntity> entityWrapper)
            => id switch
            {
                int intId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionInt)! == intId,
                string stringId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionString)! == stringId,
                long longId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionLong)! == longId,
                Guid guidId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionGuid)! == guidId,
                _ => throw new NotImplementedException()
            };
    }

    public async Task<TDto> GetByIdAsync(TId id, Func<IIncludable<TEntity>, IIncludable<TEntity>> includesFunc)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await includesFunc(dbSet.As(out var set))
            .Where(GetBinaryExpression(set))
            .FirstAsync<TDto>();

        DvlSqlBinaryExpression GetBinaryExpression(DvlEntityWrapper<TEntity> entityWrapper)
            => id switch
            {
                int intId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionInt)! == intId,
                string stringId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionString)! == stringId,
                long longId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionLong)! == longId,
                Guid guidId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionGuid)! == guidId,
                _ => throw new NotImplementedException()
            };
    }

    public async Task<List<TDto?>> GetByIdsAsync(IEnumerable<TId> ids,
        Func<IIncludable<TEntity>, IIncludable<TEntity>> includesFunc)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await includesFunc(dbSet.As(out var set))
            .Where(set.InExp(p => p.Id, ids.ToArray()))
            .ToListAsync<TDto>();
    }

    public async Task<TDto?> GetByIdOrDefaultAsync(TId id,
        Func<IIncludable<TEntity>, IIncludable<TEntity>> includesFunc)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await includesFunc(dbSet.As(out var set))
            .Where(GetBinaryExpression(set))
            .FirstOrDefaultAsync<TDto>();

        DvlSqlBinaryExpression GetBinaryExpression(DvlEntityWrapper<TEntity> entityWrapper)
            => id switch
            {
                int intId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionInt)! == intId,
                string stringId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionString)! == stringId,
                long longId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionLong)! == longId,
                Guid guidId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionGuid)! == guidId,
                _ => throw new NotImplementedException()
            };
    }
}