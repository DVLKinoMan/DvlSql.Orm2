using DvlSql.Domain;

namespace Dvali.Orm.SqlServer.Api.TestApi.Persistence.Entities;

public class Address : DvlSqlEntityBase<int>
{
   public string? Street { get; set; }
   public string? City { get; set; }
   public string? State { get; set; }
   public string? Zip { get; set; }

   [RemoveCascade]
   public List<Person> Persons { get; set; } = [];
}