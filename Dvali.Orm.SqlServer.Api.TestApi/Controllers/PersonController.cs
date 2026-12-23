using Dvali.Orm.SqlServer.Api.TestApi.Persistence.Entities;
using Microsoft.AspNetCore.Mvc;
using Dvali.Orm;

namespace Dvali.Orm.SqlServer.Api.TestApi.Controllers;

[ApiController]
[Route("[controller]")]
public class PersonController(IDvlRepository<Person, int> repository)
    : DvlControllerBase<Person, int>(repository)
{
}