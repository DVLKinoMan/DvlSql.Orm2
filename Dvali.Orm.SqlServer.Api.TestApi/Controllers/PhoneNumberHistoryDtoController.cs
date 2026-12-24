using Dvali.Orm;
using Dvali.Orm.SqlServer.Api;
using DvlSql.Domain;
using Microsoft.AspNetCore.Mvc;
using Dvali.Orm.SqlServer.Api.TestApi.Persistence.Entities;
using Dvali.Orm.SqlServer.Api.TestApi.Features.DtoCommands;

namespace Dvali.Orm.SqlServer.Api.TestApi.Controllers;

[ApiController]
[Route("[controller]")]
public class PhoneNumberHistoryDtoController(ICommandDtoRepository<PhoneNumberHistoryDto, PhoneNumberHistory, int> repository)
    : DvlControllerDtoBase<PhoneNumberHistoryDto, PhoneNumberHistory, int>(repository)
{
}
