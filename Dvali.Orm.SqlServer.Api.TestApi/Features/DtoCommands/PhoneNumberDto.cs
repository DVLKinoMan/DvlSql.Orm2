using DvlSql.Domain;
using System;
using System.Collections.Generic;
using Dvali.Orm.SqlServer.Api.TestApi.Persistence.Entities;

namespace Dvali.Orm.SqlServer.Api.TestApi.Features.DtoCommands;

public class PhoneNumberDto : DvlCommandDtoBase<PhoneNumber>
{
    public string Value { get; set; }
    public bool IsDefault { get; set; }
    public bool IsWorkPhone { get; set; }
    public int PersonId { get; set; }
    public int? AddressId { get; set; }
    public PersonDto Person { get; set; }
    public AddressDto? Address { get; set; }
    public List<PhoneNumberHistoryDto> PhoneNumberHistories { get; set; }
}
