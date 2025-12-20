namespace DvlSql.Orm.SqlServer.IntegrationTests.Models.Entities;

public class Book
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int PagesNumber { get; set; }

    public Book()
    {
        
    }

    public Book(string name, int pagesNumber)
    {
        Name = name;
        PagesNumber = pagesNumber;
    }
}