using DvlSql.Domain;

namespace Dvali.Orm.PostgreSql.Api;

/// <summary>
/// Like <see cref="DvlControllerDtoBase{TDto,TEntity,TId}"/>, but exposes only the endpoints whose interfaces the
/// controller implements: IDvlViewEndpoints, IDvlAddEndpoints, IDvlEditEndpoints and IDvlDeleteEndpoints, or their
/// IDvlAuthorized...Endpoints versions, which require a role. Without any of them it exposes nothing.
/// </summary>
[DvlEndpointSelection]
public abstract class DvlEndpointsControllerDtoBase<TDto, TEntity, TId>(
    ICommandDtoRepository<TDto, TEntity, TId> repository
) : DvlControllerDtoBase<TDto, TEntity, TId>(repository)
    where TDto : DvlCommandDtoBase<TEntity>
    where TEntity : DvlSqlEntityBase<TId>;
