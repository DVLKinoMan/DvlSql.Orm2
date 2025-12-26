namespace DvlSql.Orm.SqlServer.IntegrationTests.Models.Dtos;

public class PersonCommandDto : DvlCommandDtoBase<Person>, IQueryIncludable<Person>
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public int? AddressId { get; set; }
    public int? CountryId { get; set; }
    public AddressCommandDto? Address { get; set; }
    public CountryCommandDto? Country { get; set; }

    public List<PhoneNumberCommandDto> PhoneNumbers { get; set; } = [];

    public string? PhoneNumber => Entity.PhoneNumbers?.FirstOrDefault()?.Value;

    public static Func<IIncludable<Person>, IIncludable<Person>> QueryIncludesFunc { get; } =
        p => p
        .Include(p => p.Country).ThenInclude(c => c.Address)
        .Include(p => p.Country).ThenInclude(c => c.Cities)
        .Include(p => p.Address)
        .Include(p => p.PhoneNumbers).ThenInclude(p => p.Address)
        .Include(p => p.PhoneNumbers).ThenInclude(p => p.PhoneNumberHistories);
}