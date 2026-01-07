namespace DvlSql.Orm.SqlServer;

public class CommandDtoRepositoryBase<TDto, TEntity>(
    DvlSqlDbContext context,
    IOrmFilterVisitor<TEntity> ormFilterVisitor)
    : QueryDtoRepositoryBase<TDto, TEntity>(context, ormFilterVisitor),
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

    public async Task<List<object>> AddAsync(TDto dto,
        Func<IIncludeExecutable<TEntity>, IIncludeExecutable<TEntity>> includesFunc)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await includesFunc(dbSet.Add(dto)).ExecuteAsync();
    }

    public async Task<List<object>> AddRangeAsync(IEnumerable<TDto> dtos)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.AddRange(dtos).ExecuteAsync();
    }

    public async Task<List<object>> AddRangeWithIncludesAsync<TInclude>(IEnumerable<TInclude> dtos)
        where TInclude : DvlCommandDtoBaseIncludable<TEntity>
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.AddRangeWithIncludes(dtos).ExecuteAsync();
    }

    public async Task<List<object>> AddRangeAsync(IEnumerable<TDto> dtos,
        Func<IIncludeExecutable<TEntity>, IIncludeExecutable<TEntity>> includesFunc)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await includesFunc(dbSet.AddRange(dtos)).ExecuteAsync();
    }

    public async Task<List<object>> UpdateAsync(TDto dto)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.Update(dto).ExecuteAsync();
    }

    public async Task<List<object>> UpdateWithIncludesAsync<TInclude>(TInclude dto)
        where TInclude : DvlCommandDtoBaseIncludable<TEntity>
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.UpdateWithIncludes(dto).ExecuteAsync();
    }

    public async Task<List<object>> UpdateAsync(TDto dto,
        Func<IUpdateIncludeExecutable<TEntity>, IUpdateIncludeExecutable<TEntity>> includesFunc)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await includesFunc(dbSet.Update(dto)).ExecuteAsync();
    }

    public async Task<List<object>> UpdateRangeAsync(IEnumerable<TDto> dtos)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.UpdateRange(dtos).ExecuteAsync();
    }

    public async Task<List<object>> UpdateRangeWithIncludesAsync<TInclude>(IEnumerable<TInclude> dtos)
        where TInclude : DvlCommandDtoBaseIncludable<TEntity>
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.UpdateRangeWithIncludes(dtos).ExecuteAsync();
    }

    public async Task<List<object>> UpdateRangeAsync(IEnumerable<TDto> dtos,
        Func<IUpdateIncludeExecutable<TEntity>, IUpdateIncludeExecutable<TEntity>> includesFunc)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await includesFunc(dbSet.UpdateRange(dtos)).ExecuteAsync();
    }

    public async Task<List<object>> RemoveAsync(TDto dto)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.Remove(dto).ExecuteAsync();
    }

    public async Task<List<object>> RemoveWithIncludesAsync<TInclude>(TInclude dto)
        where TInclude : DvlCommandDtoBaseIncludable<TEntity>
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.RemoveWithIncludes(dto).ExecuteAsync();
    }

    public async Task<List<object>> RemoveAsync(TDto dto,
        Func<IIncludeExecutable<TEntity>, IIncludeExecutable<TEntity>> includesFunc)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await includesFunc(dbSet.Remove(dto)).ExecuteAsync();
    }

    public async Task<List<object>> RemoveRangeAsync(IEnumerable<TDto> dtos)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.RemoveRange(dtos).ExecuteAsync();
    }

    public async Task<List<object>> RemoveRangeWithIncludesAsync<TInclude>(IEnumerable<TInclude> dtos)
        where TInclude : DvlCommandDtoBaseIncludable<TEntity>
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.RemoveRangeWithIncludes(dtos).ExecuteAsync();
    }

    public async Task<List<object>> RemoveRangeAsync(IEnumerable<TDto> dtos,
        Func<IIncludeExecutable<TEntity>, IIncludeExecutable<TEntity>> includesFunc)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await includesFunc(dbSet.RemoveRange(dtos)).ExecuteAsync();
    }
}

public class CommandDtoRepositoryBase<TDto, TEntity, TId>(
    DvlSqlDbContext context,
    IOrmFilterVisitor<TEntity> ormFilterVisitor)
    : QueryDtoRepositoryBase<TDto, TEntity, TId>(context, ormFilterVisitor),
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

    public async Task<List<object>> AddAsync(TDto dto,
        Func<IIncludeExecutable<TEntity>, IIncludeExecutable<TEntity>> includesFunc)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await includesFunc(dbSet.Add(dto)).ExecuteAsync();
    }

    public async Task<List<object>> AddRangeAsync(IEnumerable<TDto> dtos)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.AddRange(dtos).ExecuteAsync();
    }

    public async Task<List<object>> AddRangeWithIncludesAsync<TInclude>(IEnumerable<TInclude> dtos)
        where TInclude : DvlCommandDtoBaseIncludable<TEntity>
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.AddRangeWithIncludes(dtos).ExecuteAsync();
    }

    public async Task<List<object>> AddRangeAsync(IEnumerable<TDto> dtos,
        Func<IIncludeExecutable<TEntity>, IIncludeExecutable<TEntity>> includesFunc)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await includesFunc(dbSet.AddRange(dtos)).ExecuteAsync();
    }

    public async Task<List<object>> UpdateAsync(TDto dto)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.Update(dto).ExecuteAsync();
    }

    public async Task<List<object>> UpdateWithIncludesAsync<TInclude>(TInclude dto)
        where TInclude : DvlCommandDtoBaseIncludable<TEntity>
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.UpdateWithIncludes(dto).ExecuteAsync();
    }

    public async Task<List<object>> UpdateAsync(TDto dto,
        Func<IUpdateIncludeExecutable<TEntity>, IUpdateIncludeExecutable<TEntity>> includesFunc)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await includesFunc(dbSet.Update(dto)).ExecuteAsync();
    }

    public async Task<List<object>> UpdateRangeAsync(IEnumerable<TDto> dtos)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.UpdateRange(dtos).ExecuteAsync();
    }

    public async Task<List<object>> UpdateRangeWithIncludesAsync<TInclude>(IEnumerable<TInclude> dtos)
        where TInclude : DvlCommandDtoBaseIncludable<TEntity>
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.UpdateRangeWithIncludes(dtos).ExecuteAsync();
    }

    public async Task<List<object>> UpdateRangeAsync(IEnumerable<TDto> dtos,
        Func<IUpdateIncludeExecutable<TEntity>, IUpdateIncludeExecutable<TEntity>> includesFunc)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await includesFunc(dbSet.UpdateRange(dtos)).ExecuteAsync();
    }

    public async Task<List<object>> RemoveAsync(TDto dto)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.Remove(dto).ExecuteAsync();
    }

    public async Task<List<object>> RemoveWithIncludesAsync<TInclude>(TInclude dto)
        where TInclude : DvlCommandDtoBaseIncludable<TEntity>
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.RemoveWithIncludes(dto).ExecuteAsync();
    }

    public async Task<List<object>> RemoveAsync(TDto dto,
        Func<IIncludeExecutable<TEntity>, IIncludeExecutable<TEntity>> includesFunc)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await includesFunc(dbSet.Remove(dto)).ExecuteAsync();
    }

    public async Task<List<object>> RemoveRangeAsync(IEnumerable<TDto> dtos)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.RemoveRange(dtos).ExecuteAsync();
    }

    public async Task<List<object>> RemoveRangeWithIncludesAsync<TInclude>(IEnumerable<TInclude> dtos)
        where TInclude : DvlCommandDtoBaseIncludable<TEntity>
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await dbSet.RemoveRangeWithIncludes(dtos).ExecuteAsync();
    }

    public async Task<List<object>> RemoveRangeAsync(IEnumerable<TDto> dtos,
        Func<IIncludeExecutable<TEntity>, IIncludeExecutable<TEntity>> includesFunc)
    {
        var dbSet = Context.GetDbSet<TEntity>();

        return await includesFunc(dbSet.RemoveRange(dtos)).ExecuteAsync();
    }
}