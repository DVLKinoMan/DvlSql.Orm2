namespace DvlSql.Orm.Console.Entities;

public class Address : DvlSqlEntityBase<int>
{
   public string? Street { get; set; }
   public string? City { get; set; }
   public string? State { get; set; }
   public string? Zip { get; set; }
}