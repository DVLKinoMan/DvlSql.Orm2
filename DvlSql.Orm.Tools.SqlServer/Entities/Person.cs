using System;
using System.Collections.Generic;
using DvlSql.Domain;

namespace DvlSql.Orm.Tools.SqlServer.Entities;

public class Person : DvlSqlEntityBase<int>
{
    public string Name { get; set; }
    public int Age { get; set; }
    [ForeignKey(typeof(Country))]
    public int? CountryId { get; set; }

    [ForeignKey(typeof(Address))]
    public int? AddressId { get; set; }

    [ForeignKey(typeof(PersonDetail))]
    public Guid? PersonDetailId { get; set; }


    public Country? Country { get; set; }
    public Address? Address { get; set; }
    public PersonDetail? PersonDetail { get; set; }

    [RemoveCascade]
    public List<PhoneNumber> PhoneNumbers { get; set; } = new();
}
