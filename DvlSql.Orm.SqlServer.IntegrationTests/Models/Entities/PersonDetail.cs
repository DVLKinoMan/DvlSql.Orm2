namespace DvlSql.Orm.SqlServer.IntegrationTests.Models.Entities;

public class PersonDetail : DvlSqlEntityBase<Guid>
{
    public string MiddleName { get; set; }
    public int Level { get; set; }
    public string Biography { get; set; }
}