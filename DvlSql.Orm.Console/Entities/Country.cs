namespace DvlSql.Orm.Console.Entities;

public class Country : DvlSqlEntityBase<int>
{
    public string Name { get; set; }
    public int Density { get; set; }
}