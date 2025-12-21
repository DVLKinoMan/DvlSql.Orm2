namespace DvlSql.Orm.SqlServer.IntegrationTests.Models.Dtos;

public class PhoneNumberDto : DvlDtoBase<PhoneNumber>
{
    public int Id { get; set; }
    public string Value { get; set; }
    public int PersonId { get; set; }
    public bool IsDefault { get; set; }
    [Name("IsWorkPhone")]
    public bool ForWork { get; set; }
    public int? AddressId { get; set; }
    public AddressDto? Address { get; set; }
    public PersonDto? Person { get; set; }
    public List<PhoneNumberHistoryDto>? PhoneNumberHistories { get; set; }
}