using DvlSql.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Dvali.Orm.PostgreSql.Api;

[DvlEndpointSelection(ExposeAllByDefault = true)]
public class DvlControllerDtoBase<TDto, TEntity, TId>(
    ICommandDtoRepository<TDto, TEntity, TId> repository
) : ControllerBase
    where TDto : DvlCommandDtoBase<TEntity>
    where TEntity : DvlSqlEntityBase<TId>
{
    [HttpPost("Get/ById")]
    [DvlEndpoint(DvlEndpointKind.View)]
    public async Task<IActionResult> GetByIdAsync([FromBody] DvlQueryDtoById<TId> query)
    {
        var entity = await repository.GetByQueryIdAsync(query);
        return Ok(entity);
    }

    [HttpPost("Get/ByIds")]
    [DvlEndpoint(DvlEndpointKind.View)]
    public async Task<IActionResult> GetByIdsAsync([FromBody] DvlQueryDtoByIds<TId> query)
    {
        var entities = await repository.GetByQueryIdsAsync(query);
        return Ok(entities);
    }

    [HttpPost("Get/List")]
    [DvlEndpoint(DvlEndpointKind.View)]
    public async Task<IActionResult> GetListAsync([FromBody] DvlQueryList query)
    {
        var entities = await repository.GetByQueryListAsync(query);
        return Ok(entities);
    }

    [HttpPost("Add")]
    [DvlEndpoint(DvlEndpointKind.Add)]
    public async Task<IActionResult> AddAsync([FromBody] DvlCommandDto<TDto, TEntity> command)
    {
        await repository.AddAsync(command);
        return Ok();
    }

    [HttpPost("Add/Range")]
    [DvlEndpoint(DvlEndpointKind.Add)]
    public async Task<IActionResult> AddRangeAsync([FromBody] DvlRangeCommandDto<TDto, TEntity> command)
    {
        await repository.AddRangeAsync(command);
        return Ok();
    }

    [HttpPut("Update")]
    [DvlEndpoint(DvlEndpointKind.Edit)]
    public async Task<IActionResult> UpdateAsync([FromBody] DvlCommandDto<TDto, TEntity> command)
    {
        await repository.UpdateAsync(command);
        return Ok();
    }

    [HttpPut("Update/Range")]
    [DvlEndpoint(DvlEndpointKind.Edit)]
    public async Task<IActionResult> UpdateRangeAsync([FromBody] DvlRangeCommandDto<TDto, TEntity> command)
    {
        await repository.UpdateRangeAsync(command);
        return Ok();
    }

    [HttpDelete("Remove")]
    [DvlEndpoint(DvlEndpointKind.Delete)]
    public async Task<IActionResult> DeleteAsync([FromBody] DvlCommandDto<TDto, TEntity> command)
    {
        await repository.RemoveAsync(command);
        return Ok();
    }

    [HttpDelete("Remove/Range")]
    [DvlEndpoint(DvlEndpointKind.Delete)]
    public async Task<IActionResult> DeleteRangeAsync([FromBody] DvlRangeCommandDto<TDto, TEntity> command)
    {
        await repository.RemoveRangeAsync(command);
        return Ok();
    }
}