namespace DvlSql.Orm.PostgreSql;

public class CommandDtoRepositoryBase<TDto, TEntity>(DvlSqlDbContext context)
    : QueryDtoRepositoryBase<TDto, TEntity>(context),
        ICommandDtoRepositoryBase<TDto, TEntity>
    where TDto : DvlCommandDtoBase<TEntity>
    where TEntity : DvlSqlEntityBase
{
    public async Task<List<object>> Add(TDto dto)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.Add(dto).ExecuteAsync();
    }
    
    public async Task<List<object>> Add(TDto dto, Func<IIncludeExecutable<TEntity>, IIncludeExecutable<TEntity>> includesFunc)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await includesFunc(dbSet.Add(dto)).ExecuteAsync();
    }
    
    public async Task<List<object>> AddRange(IEnumerable<TDto> dtos)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.AddRange(dtos).ExecuteAsync();
    }

    public async Task<List<object>> Update(TDto dto)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.Update(dto).ExecuteAsync();
    }

    public async Task<List<object>> UpdateRange(IEnumerable<TDto> dtos)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.UpdateRange(dtos).ExecuteAsync();
    }

    public async Task<List<object>> Remove(TDto dto)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.Remove(dto).ExecuteAsync();
    }

    public async Task<List<object>> RemoveRange(IEnumerable<TDto> dtos)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.RemoveRange(dtos).ExecuteAsync();
    }
}

public class CommandDtoRepositoryBase<TDto, TEntity, TId>(DvlSqlDbContext context)
    : QueryDtoRepositoryBase<TDto, TEntity, TId>(context),
        ICommandDtoRepositoryBase<TDto, TEntity, TId>
    where TDto : DvlCommandDtoBase<TEntity>
    where TEntity : DvlSqlEntityBase<TId>
{
    public async Task<List<object>> Add(TDto dto)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.Add(dto).ExecuteAsync();
    }
    
    public async Task<List<object>> Add(TDto dto, Func<IIncludeExecutable<TEntity>, IIncludeExecutable<TEntity>> includesFunc)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await includesFunc(dbSet.Add(dto)).ExecuteAsync();
    }
    
    public async Task<List<object>> AddRange(IEnumerable<TDto> dtos)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.AddRange(dtos).ExecuteAsync();
    }

    public async Task<List<object>> Update(TDto dto)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.Update(dto).ExecuteAsync();
    }

    public async Task<List<object>> UpdateRange(IEnumerable<TDto> dtos)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.UpdateRange(dtos).ExecuteAsync();
    }

    public async Task<List<object>> Remove(TDto dto)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.Remove(dto).ExecuteAsync();
    }

    public async Task<List<object>> RemoveRange(IEnumerable<TDto> dtos)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.RemoveRange(dtos).ExecuteAsync();
    }
}