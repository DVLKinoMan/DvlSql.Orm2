using DvlSql.Expressions;
using Dvali.Orm.Extensions;

namespace Dvali.Orm.PostgreSql;

public class DvlRepositoryBase<TEntity>(DvlSqlDbContext context, IOrmFilterVisitor<TEntity> ormFilterVisitor)
    : IDvlRepository<TEntity>
    where TEntity : DvlSqlEntityBase
{
    protected readonly DvlSqlDbContext Context = context;

    public async Task<List<object>> AddAsync(TEntity entity)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.Add(entity).ExecuteAsync();
    }

    public async Task<List<object>> AddAsync(DvlCommand<TEntity> command)
    {
        if (command.Includes.Count == 0)
            return await AddAsync(command.Entity);

        throw new NotSupportedException("Includes are not supported for commands yet.");
    }

    public async Task<List<object>> AddAsync(TEntity entity,
        Func<IIncludeExecutable<TEntity>, IIncludeExecutable<TEntity>> includesFunc)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await includesFunc(dbSet.Add(entity)).ExecuteAsync();
    }

    public async Task<List<object>> AddRangeAsync(IEnumerable<TEntity> entities)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.AddRange(entities).ExecuteAsync();
    }

    public async Task<List<object>> AddRangeAsync(DvlRangeCommand<TEntity> command)
    {
        if (command.Includes.Count == 0)
            return await AddRangeAsync(command.Entities);

        throw new NotSupportedException("Includes are not supported for commands yet.");
    }

    public async Task<List<object>> AddRangeAsync(IEnumerable<TEntity> entities,
        Func<IIncludeExecutable<TEntity>, IIncludeExecutable<TEntity>> includesFunc)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await includesFunc(dbSet.AddRange(entities)).ExecuteAsync();
    }

    public async Task<List<object>> UpdateAsync(TEntity entity)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.Update(entity).ExecuteAsync();
    }

    public async Task<List<object>> UpdateAsync(DvlCommand<TEntity> command)
    {
        if (command.Includes.Count == 0)
            return await UpdateAsync(command.Entity);

        throw new NotSupportedException("Includes are not supported for commands yet.");
    }

    public async Task<List<object>> UpdateRangeAsync(IEnumerable<TEntity> entities)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.UpdateRange(entities).ExecuteAsync();
    }

    public async Task<List<object>> UpdateRangeAsync(DvlRangeCommand<TEntity> command)
    {
        if (command.Includes.Count == 0)
            return await UpdateRangeAsync(command.Entities);

        throw new NotSupportedException("Includes are not supported for commands yet.");
    }

    public async Task<List<object>> RemoveAsync(TEntity entity)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.Remove(entity).ExecuteAsync();
    }

    public async Task<List<object>> RemoveAsync(DvlCommand<TEntity> command)
    {
        if (command.Includes.Count == 0)
            return await RemoveAsync(command.Entity);

        throw new NotSupportedException("Includes are not supported for commands yet.");
    }

    public async Task<List<object>> RemoveRangeAsync(IEnumerable<TEntity> entities)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.RemoveRange(entities).ExecuteAsync();
    }

    public async Task<List<object>> RemoveRangeAsync(DvlRangeCommand<TEntity> command)
    {
        if (command.Includes.Count == 0)
            return await RemoveRangeAsync(command.Entities);

        throw new NotSupportedException("Includes are not supported for commands yet.");
    }

    public async Task<List<TEntity>> GetByQueryListAsync(DvlQueryList query)
    {
        var binaryExp = query.Filter.Accept(ormFilterVisitor);

        return query.Includes.Count != 0
            ? await ormFilterVisitor.GetOrderedExecutable(query.OrderBy, v => v.GetExecutable(binaryExp, query.Includes))
                .Skip(query.PageIndex * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync()
            : await ormFilterVisitor.GetOrderedExecutable(query.OrderBy, v => v.GetExecutable(binaryExp))
                .Skip(query.PageIndex * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();
    }
}

public class DvlRepositoryBase<T, TId>(DvlSqlDbContext context, IOrmFilterVisitor<T> ormFilterVisitor)
    : DvlRepositoryBase<T>(context, ormFilterVisitor), IDvlRepository<T, TId>
    where T : DvlSqlEntityBase<TId>
{
    public async Task<T> GetByIdAsync(TId id)
    {
        var dbSet = Context.GetDbSet<T>();

        return await dbSet.As(out var set)
            .Where(GetBinaryExpression(set))
            .FirstAsync();

        DvlSqlBinaryExpression GetBinaryExpression(DvlEntityWrapper<T> entityWrapper)
            => id switch
            {
                int intId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionInt)! == intId,
                string stringId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionString)! == stringId,
                long longId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionLong)! == longId,
                Guid guidId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionGuid)! == guidId,
                _ => throw new NotImplementedException()
            };
    }

    public async Task<T> GetByQueryIdAsync(DvlQueryById<TId> query)
    {
        if (query.Includes.Count == 0)
            return await GetByIdAsync(query.Id);

        var filter = new DvlExactMatchFilter<TId>()
            { Exact = query.Id, PropertyPath = EntityRelationshipHelper.GetPrimaryKeyProperty<T>().Name };
        var queryList = new DvlQueryList { Filter = filter, Includes = query.Includes, PageSize = 1, PageIndex = 0 };

        return (await GetByQueryListAsync(queryList)).First();
    }

    public async Task<List<T?>> GetByIdsAsync(IEnumerable<TId> ids)
    {
        var dbSet = Context.GetDbSet<T>();

        return await dbSet.As(out var set)
            .Where(set.InExp(s => s.Id, ids.ToArray()))
            .ToListAsync();
    }

    public async Task<List<T?>> GetByQueryIdsAsync(DvlQueryByIds<TId> query)
    {
        if (query.Ids.Count == 0)
            return [];

        if (query.Includes.Count == 0)
            return await GetByIdsAsync(query.Ids);

        var filter = new DvlContainsCollectionFilter<TId>()
        {
            ChooseFrom = query.Ids,
            Values = query.Ids,
            PropertyPath = EntityRelationshipHelper.GetPrimaryKeyProperty<T>().Name
        };
        var queryList = new DvlQueryList
            { Filter = filter, Includes = query.Includes, PageSize = query.Ids.Count, PageIndex = 0 };

        return await GetByQueryListAsync(queryList);
    }

    public async Task<T?> GetByIdOrDefaultAsync(TId id)
    {
        var dbSet = Context.GetDbSet<T>();

        return await dbSet.As(out var set)
            .Where(GetBinaryExpression(set))
            .FirstOrDefaultAsync();

        DvlSqlBinaryExpression GetBinaryExpression(DvlEntityWrapper<T> entityWrapper)
            => id switch
            {
                int intId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionInt)! == intId,
                string stringId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionString)! == stringId,
                long longId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionLong)! == longId,
                Guid guidId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionGuid)! == guidId,
                _ => throw new NotImplementedException()
            };
    }

    public async Task<T> GetByIdAsync(TId id, Func<IIncludable<T>, IIncludable<T>> includesFunc)
    {
        var dbSet = Context.GetDbSet<T>();

        return await includesFunc(dbSet.As(out var set))
            .Where(GetBinaryExpression(set))
            .FirstAsync();

        DvlSqlBinaryExpression GetBinaryExpression(DvlEntityWrapper<T> entityWrapper)
            => id switch
            {
                int intId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionInt)! == intId,
                string stringId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionString)! == stringId,
                long longId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionLong)! == longId,
                Guid guidId => (entityWrapper.MemberExp(s => s.Id) as DvlSqlMemberExpressionGuid)! == guidId,
                _ => throw new NotImplementedException()
            };
    }

    public async Task<List<T?>> GetByIdsAsync(IEnumerable<TId> ids, Func<IIncludable<T>, IIncludable<T>> includesFunc)
    {
        var dbSet = Context.GetDbSet<T>();

        return await includesFunc(dbSet.As(out var set))
            .Where(set.InExp(s => s.Id, ids.ToArray()))
            .ToListAsync();
    }

    public async Task<T?> GetByIdOrDefaultAsync(TId id, Func<IIncludable<T>, IIncludable<T>> includesFunc)
    {
        var dbSet = Context.GetDbSet<T>();

        return await includesFunc(dbSet.As(out var set))
            .Where(GetBinaryExpression(set))
            .FirstOrDefaultAsync();

        DvlSqlBinaryExpression GetBinaryExpression(DvlEntityWrapper<T> entityWrapper)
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