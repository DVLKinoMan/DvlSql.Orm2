using System;
using System.Collections.Generic;
using DvlSql.Domain;

namespace DvlSql.Orm.Tools.SqlServer.Entities;

public class Country : DvlSqlEntityBase<int>
{
    public string Name { get; set; }
    public int Density { get; set; }
    [ForeignKey(typeof(Address))]
    public int? AddressId { get; set; }


    public Address? Address { get; set; }

    [RemoveCascade]
    public List<Person> Persons { get; set; } = new();
    [RemoveCascade]
    public List<City> Cities { get; set; } = new();
}
