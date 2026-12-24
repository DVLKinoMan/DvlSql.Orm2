using DvlSql.Domain;
using System;
using System.Collections.Generic;
using Dvali.Orm.SqlServer.Api.TestApi.Persistence.Entities;

namespace Dvali.Orm.SqlServer.Api.TestApi.Features.DtoCommands;

public class AddressDto : DvlCommandDtoBase<Address>
{
    public string? Street { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Zip { get; set; }
    public List<PersonDto> Persons { get; set; }
}
