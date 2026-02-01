using DvlSql.Domain;

namespace DvlSql.Orm.SqlServer.Api.TestApi.Entities;

public class Address : DvlSqlEntityBase<int>
{
   public string? Street { get; set; }
   public string? City { get; set; }
   public string? State { get; set; }
   public string? Zip { get; set; }

   [RemoveCascade]
   public List<Person> Persons { get; set; } = [];
}