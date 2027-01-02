using DvlSql.Domain;

namespace Dvali.Orm.PostgreSql.Api;

/// <summary>
/// Like <see cref="DvlControllerBase{TEntity,TId}"/>, but exposes only the endpoints whose interfaces the controller
/// implements: IDvlViewEndpoints, IDvlAddEndpoints, IDvlEditEndpoints and IDvlDeleteEndpoints, or their
/// IDvlAuthorized...Endpoints versions, which require a role. Without any of them it exposes nothing.
/// </summary>
[DvlEndpointSelection]
public abstract class DvlEndpointsControllerBase<TEntity, TId>(
    IDvlRepository<TEntity, TId> repository
) : DvlControllerBase<TEntity, TId>(repository)
    where TEntity : DvlSqlEntityBase<TId>;
