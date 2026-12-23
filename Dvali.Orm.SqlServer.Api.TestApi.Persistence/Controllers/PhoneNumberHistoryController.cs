using Dvali.Orm;
using Microsoft.AspNetCore.Mvc;
using Dvali.Orm.SqlServer.Api.TestApi.Persistence.Entities;

namespace Dvali.Orm.SqlServer.Api.TestApi.Persistence.Controllers;

[ApiController]
[Route("[controller]")]
public class PhoneNumberHistoryController(IDvlRepository<PhoneNumberHistory, int> repository)
    : DvlControllerBase<PhoneNumberHistory, int>(repository)
{
}
