using DvlSql.Domain;

namespace DvlSql.Orm.SqlServer.Api.TestApi.Entities;

public class PhoneNumber : DvlSqlEntityBase<int>
{
    public string Value { get; set; }
    public bool IsDefault { get; set; }
    [Name("ForWork")]
    public bool IsWorkPhone { get; set; }
    [ForeignKey(typeof(Person))]
    public int PersonId { get; set; }
    [ForeignKey(typeof(Address))]
    public int? AddressId { get; set; }
    
    public Person Person { get; set; }
    [RemoveCascade]
    public Address? Address { get; set; }
    
    public List<PhoneNumberHistory> PhoneNumberHistories { get; set; }
}