using System;
using System.Collections.Generic;
using DvlSql.Domain;

namespace DvlSql.Orm.Tools.SqlServer.Entities;

public class Address : DvlSqlEntityBase<int>
{
    public string? Street { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Zip { get; set; }

    [RemoveCascade]
    public List<Country> Countries { get; set; } = new();
    [RemoveCascade]
    public List<Person> Persons { get; set; } = new();
    [RemoveCascade]
    public List<PhoneNumber> PhoneNumbers { get; set; } = new();
}
