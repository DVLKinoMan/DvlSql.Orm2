using DvlSql.Domain;
using System;
using System.Collections.Generic;
using Dvali.Orm.SqlServer.Api.TestApi.Persistence.Entities;

namespace Dvali.Orm.SqlServer.Api.TestApi.Features.DtoCommands;

public class PersonDto : DvlCommandDtoBase<Person>
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string? ImageUrl { get; set; }
    public Guid? PersonDetailId { get; set; }
    public int? CountryId { get; set; }
    public int? AddressId { get; set; }
    public CountryDto? Country { get; set; }
    public AddressDto? Address { get; set; }
    public string IgnoredName { get; set; }
    public List<PhoneNumberDto> PhoneNumbers { get; set; }
    public PersonDetailDto? PersonDetail { get; set; }
}
