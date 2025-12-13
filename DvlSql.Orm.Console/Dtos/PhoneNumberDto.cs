using DvlSql.Orm.Console.Entities;

namespace DvlSql.Orm.Console.Dtos;

public class PhoneNumberDto : DvlDtoBase<PhoneNumber>
{
    public int Id { get; set; }
    public string Value { get; set; }
    public int PersonId { get; set; }
    public bool IsDefault { get; set; }
    [Name("IsWorkPhone")]
    public bool ForWork { get; set; }
    public AddressDto? Address { get; set; }
    public PersonDto? Person { get; set; }
}