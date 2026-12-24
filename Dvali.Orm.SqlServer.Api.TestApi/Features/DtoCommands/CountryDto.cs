using DvlSql.Domain;
using System;
using System.Collections.Generic;
using Dvali.Orm.SqlServer.Api.TestApi.Persistence.Entities;

namespace Dvali.Orm.SqlServer.Api.TestApi.Features.DtoCommands;

public class CountryDto : DvlCommandDtoBase<Country>
{
    public string Name { get; set; }
    public int Density { get; set; }
    public int? AddressId { get; set; }
    public AddressDto Address { get; set; }
    public List<CityDto> Cities { get; set; }
}
