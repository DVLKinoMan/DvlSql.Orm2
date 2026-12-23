using Dvali.Orm;
using Microsoft.AspNetCore.Mvc;
using Dvali.Orm.SqlServer.Api.TestApi.Persistence.Entities;

namespace Dvali.Orm.SqlServer.Api.TestApi.Persistence.Controllers;

[ApiController]
[Route("[controller]")]
public class PhoneNumberController(IDvlRepository<PhoneNumber, int> repository)
    : DvlControllerBase<PhoneNumber, int>(repository)
{
}
