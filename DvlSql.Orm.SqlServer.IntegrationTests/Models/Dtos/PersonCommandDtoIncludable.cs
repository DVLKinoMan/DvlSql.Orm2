namespace DvlSql.Orm.SqlServer.IntegrationTests.Models.Dtos;

public class PersonCommandDtoIncludable : DvlCommandDtoBaseIncludable<Person>
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public int? AddressId { get; set; }
    public int? CountryId { get; set; }
    public Guid? PersonDetailId { get; set; }
    public AddressCommandDto? Address { get; set; }
    public CountryCommandDto? Country { get; set; }

    public List<PhoneNumberCommandDto> PhoneNumbers { get; set; } = [];

    public string? PhoneNumber => Entity.PhoneNumbers?.FirstOrDefault()?.Value;
}