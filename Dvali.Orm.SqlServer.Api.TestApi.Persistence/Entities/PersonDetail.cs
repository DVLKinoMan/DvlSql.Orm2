namespace Dvali.Orm.SqlServer.Api.TestApi.Persistence.Entities;

public class PersonDetail : DvlSqlEntityBase<Guid>
{
    public string MiddleName { get; set; }
    public int Level { get; set; }
    public string Biography { get; set; }
}