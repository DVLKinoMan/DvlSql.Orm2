namespace Dvali.Orm.SqlServer.Api.TestApi.Persistence.Entities;

public class Person : DvlSqlEntityBase<int>
{
    // public int Id { get; set; }
    // public int PersonId { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    /// <summary>
    /// Address of the photo, or the photo itself as a data URL
    /// </summary>
    public string? ImageUrl { get; set; }
    [ForeignKey(typeof(PersonDetail))]
    public Guid? PersonDetailId { get; set; }
    [ForeignKey(typeof(Country))]
    public int? CountryId { get; set; }
    [ForeignKey(typeof(Address))]
    public int? AddressId { get; set; }
    public Country? Country { get; set; }
    [RemoveCascade]
    public Address? Address { get; set; }
    
    [Ignore]
    public string IgnoredName { get; set; }
    
    [RemoveCascade]
    public List<PhoneNumber> PhoneNumbers { get; set; }
    
    public PersonDetail? PersonDetail { get; set; }
}