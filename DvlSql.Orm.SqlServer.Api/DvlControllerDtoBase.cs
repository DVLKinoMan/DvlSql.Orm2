using DvlSql.Domain;
using Microsoft.AspNetCore.Mvc;

namespace DvlSql.Orm.SqlServer.Api;

public class DvlControllerDtoBase<TDto, TEntity, TId>(
    ICommandDtoRepository<TDto, TEntity, TId> repository
) : ControllerBase
    where TDto : DvlCommandDtoBase<TEntity>
    where TEntity : DvlSqlEntityBase<TId>
{
    [HttpPost("Get/ById")]
    public async Task<IActionResult> GetByIdAsync([FromBody] DvlQueryDtoById<TId> query)
    {
        var entity = await repository.GetByQueryIdAsync(query);
        return Ok(entity);
    }

    [HttpPost("Get/ByIds")]
    public async Task<IActionResult> GetByIdsAsync([FromBody] DvlQueryDtoByIds<TId> query)
    {
        var entities = await repository.GetByQueryIdsAsync(query);
        return Ok(entities);
    }

    [HttpPost("Get/List")]
    public async Task<IActionResult> GetListAsync([FromBody] DvlQueryList query)
    {
        var entities = await repository.GetByQueryListAsync(query);
        return Ok(entities);
    }

    [HttpPost("Add")]
    public async Task<IActionResult> AddAsync([FromBody] DvlCommandDto<TDto, TEntity> command)
    {
        await repository.AddAsync(command);
        return Ok();
    }

    [HttpPost("Add/Range")]
    public async Task<IActionResult> AddRangeAsync([FromBody] DvlRangeCommandDto<TDto, TEntity> command)
    {
        await repository.AddRangeAsync(command);
        return Ok();
    }

    [HttpPut("Update")]
    public async Task<IActionResult> UpdateAsync([FromBody] DvlCommandDto<TDto, TEntity> command)
    {
        await repository.UpdateAsync(command);
        return Ok();
    }

    [HttpPut("Update/Range")]
    public async Task<IActionResult> UpdateRangeAsync([FromBody] DvlRangeCommandDto<TDto, TEntity> command)
    {
        await repository.UpdateRangeAsync(command);
        return Ok();
    }

    [HttpDelete("Remove")]
    public async Task<IActionResult> DeleteAsync([FromBody] DvlCommandDto<TDto, TEntity> command)
    {
        await repository.RemoveAsync(command);
        return Ok();
    }

    [HttpDelete("Remove/Range")]
    public async Task<IActionResult> DeleteRangeAsync([FromBody] DvlRangeCommandDto<TDto, TEntity> command)
    {
        await repository.RemoveRangeAsync(command);
        return Ok();
    }
}