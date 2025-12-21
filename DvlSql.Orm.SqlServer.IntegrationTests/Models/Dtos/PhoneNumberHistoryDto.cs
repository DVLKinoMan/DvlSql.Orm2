namespace DvlSql.Orm.SqlServer.IntegrationTests.Models.Dtos;

public class PhoneNumberHistoryDto : DvlDtoBase<PhoneNumberHistory>
{
    public int Id { get; set; }
    public PhoneNumber PhoneNumber { get; set; }
    public int PhoneNumberId { get; set; }
    public string Value { get; set; }
    public string Reason { get; set; }  
}