using Dvali.Orm;
using Dvali.Orm.SqlServer.Api;
using DvlSql.Domain;
using Microsoft.AspNetCore.Mvc;
using Dvali.Orm.SqlServer.Api.TestApi.Persistence.Entities;
using Dvali.Orm.SqlServer.Api.TestApi.Features.DtoCommands;

namespace Dvali.Orm.SqlServer.Api.TestApi.Controllers;

[ApiController]
[Route("[controller]")]
public class PersonDetailDtoController(ICommandDtoRepository<PersonDetailDto, PersonDetail, Guid> repository)
    : DvlControllerDtoBase<PersonDetailDto, PersonDetail, Guid>(repository)
{
}
