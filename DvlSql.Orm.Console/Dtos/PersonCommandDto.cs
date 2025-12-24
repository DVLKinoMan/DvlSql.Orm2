using DvlSql.Orm.Console.Entities;

namespace DvlSql.Orm.Console.Dtos;

public class PersonCommandDto : DvlCommandDtoBase<Person>
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public AddressCommandDto? Address { get; set; }
    public CountryCommandDto? Country { get; set; }

    public List<PhoneNumberCommandDto> PhoneNumbers { get; set; } = [];

    public string? PhoneNumber => Entity.PhoneNumbers?.FirstOrDefault()?.Value;
}