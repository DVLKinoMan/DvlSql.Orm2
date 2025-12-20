namespace DvlSql.Orm.SqlServer.IntegrationTests.Models.Entities;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }

    public List<Book> Books { get; set; } = new();
}