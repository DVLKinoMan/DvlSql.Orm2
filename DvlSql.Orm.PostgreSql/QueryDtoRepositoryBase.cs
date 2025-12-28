using System.Reflection;
using DvlSql.Expressions;

namespace DvlSql.Orm.PostgreSql;

public class QueryDtoRepositoryBase<TDto, TEntity>(DvlSqlDbContext context)
    : IQueryDtoRepository<TDto, TEntity>
    where TDto : DvlQueryDtoBase<TEntity>
    where TEntity : DvlSqlEntityBase
{
    protected readonly DvlSqlDbContext Context = context;
}

public class QueryDtoRepositoryBase<TDto, TEntity, TId>(DvlSqlDbContext context)
    : QueryDtoRepositoryBase<TDto, TEntity>(context),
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
                _ => throw new NotImplementedException()
            };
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
                _ => throw new NotImplementedException()
            };
    }
}