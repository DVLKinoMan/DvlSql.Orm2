using Dvali.Orm.Console.Entities;

namespace Dvali.Orm.Console.Dtos;

public class PhoneNumberCommandDto : DvlCommandDtoBase<PhoneNumber>
{
    public int Id { get; set; }
    public string Value { get; set; }
    public int PersonId { get; set; }
    public bool IsDefault { get; set; }
    [Name("IsWorkPhone")]
    public bool ForWork { get; set; }
    public AddressCommandDto? Address { get; set; }
    public PersonCommandDto? Person { get; set; }
}