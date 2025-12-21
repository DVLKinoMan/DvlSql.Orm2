namespace DvlSql.Orm.SqlServer.IntegrationTests.Models.Dtos;

public class PersonDto : DvlDtoBase<Person>
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public int? AddressId { get; set; }
    public int? CountryId { get; set; }
    public AddressDto? Address { get; set; }
    public CountryDto? Country { get; set; }

    public List<PhoneNumberDto> PhoneNumbers { get; set; } = [];

    public string? PhoneNumber => Entity.PhoneNumbers?.FirstOrDefault()?.Value;
}