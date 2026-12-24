using DvlSql.Domain;
using System;
using System.Collections.Generic;
using Dvali.Orm.SqlServer.Api.TestApi.Persistence.Entities;

namespace Dvali.Orm.SqlServer.Api.TestApi.Features.DtoCommands;

public class PhoneNumberHistoryDto : DvlCommandDtoBase<PhoneNumberHistory>
{
    public int PhoneNumberId { get; set; }
    public PhoneNumberDto PhoneNumber { get; set; }
    public string Value { get; set; }
    public DateTime ChangedAt { get; set; }
    public string? ChangedBy { get; set; }
    public string? Reason { get; set; }
}
