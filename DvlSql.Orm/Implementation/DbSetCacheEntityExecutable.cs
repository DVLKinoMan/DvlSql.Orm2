using System.Data;

namespace DvlSql.Orm.Implementation;

internal partial class DbSetCache<T>
{
    public override Task<List<TDto>> ToListAsync<TDto>(int? timeout = null,
        CommandBehavior behavior = CommandBehavior.Default,
        CancellationToken token = default)
    {
        throw new NotImplementedException();
    }

    public override Task<TDto> FirstOrDefaultAsync<TDto>(int? timeout = null, CancellationToken token = default)
    {
        throw new NotImplementedException();
    }

    public override Task<TDto> FirstAsync<TDto>(int? timeout = null, CancellationToken token = default)
    {
        throw new NotImplementedException();
    }
}