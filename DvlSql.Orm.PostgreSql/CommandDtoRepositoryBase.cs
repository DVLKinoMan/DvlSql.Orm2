namespace DvlSql.Orm.PostgreSql;

public class CommandDtoRepositoryBase<TDto, TEntity>(DvlSqlDbContext context)
    : QueryDtoRepositoryBase<TDto, TEntity>(context),
        ICommandDtoRepository<TDto, TEntity>
    where TDto : DvlCommandDtoBase<TEntity>
    where TEntity : DvlSqlEntityBase
{
    public async Task<List<object>> AddAsync(TDto dto)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.Add(dto).ExecuteAsync();
    }
    
    public async Task<List<object>> AddWithIncludesAsync<TInclude>(TInclude dto)
        where TInclude : DvlCommandDtoBaseIncludable<TEntity>
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.AddWithIncludes(dto).ExecuteAsync();
    }
    
    public async Task<List<object>> AddAsync(TDto dto, Func<IIncludeExecutable<TEntity>, IIncludeExecutable<TEntity>> includesFunc)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await includesFunc(dbSet.Add(dto)).ExecuteAsync();
    }
    
    public async Task<List<object>> AddRangeAsync(IEnumerable<TDto> dtos)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.AddRange(dtos).ExecuteAsync();
    }

    public async Task<List<object>> UpdateAsync(TDto dto)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.Update(dto).ExecuteAsync();
    }

    public async Task<List<object>> UpdateRangeAsync(IEnumerable<TDto> dtos)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.UpdateRange(dtos).ExecuteAsync();
    }

    public async Task<List<object>> RemoveAsync(TDto dto)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.Remove(dto).ExecuteAsync();
    }

    public async Task<List<object>> RemoveRangeAsync(IEnumerable<TDto> dtos)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.RemoveRange(dtos).ExecuteAsync();
    }
}

public class CommandDtoRepositoryBase<TDto, TEntity, TId>(DvlSqlDbContext context)
    : QueryDtoRepositoryBase<TDto, TEntity, TId>(context),
        ICommandDtoRepository<TDto, TEntity, TId>
    where TDto : DvlCommandDtoBase<TEntity>
    where TEntity : DvlSqlEntityBase<TId>
{
    public async Task<List<object>> AddAsync(TDto dto)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.Add(dto).ExecuteAsync();
    }
    
    public async Task<List<object>> AddWithIncludesAsync<TInclude>(TInclude dto)
        where TInclude : DvlCommandDtoBaseIncludable<TEntity>
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.AddWithIncludes(dto).ExecuteAsync();
    }
    
    public async Task<List<object>> AddAsync(TDto dto, Func<IIncludeExecutable<TEntity>, IIncludeExecutable<TEntity>> includesFunc)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await includesFunc(dbSet.Add(dto)).ExecuteAsync();
    }
    
    public async Task<List<object>> AddRangeAsync(IEnumerable<TDto> dtos)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.AddRange(dtos).ExecuteAsync();
    }

    public async Task<List<object>> UpdateAsync(TDto dto)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.Update(dto).ExecuteAsync();
    }

    public async Task<List<object>> UpdateRangeAsync(IEnumerable<TDto> dtos)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.UpdateRange(dtos).ExecuteAsync();
    }

    public async Task<List<object>> RemoveAsync(TDto dto)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.Remove(dto).ExecuteAsync();
    }

    public async Task<List<object>> RemoveRangeAsync(IEnumerable<TDto> dtos)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.RemoveRange(dtos).ExecuteAsync();
    }
}