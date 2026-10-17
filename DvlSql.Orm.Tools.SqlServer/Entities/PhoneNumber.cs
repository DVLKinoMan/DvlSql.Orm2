using System;
using System.Collections.Generic;
using DvlSql.Domain;

namespace DvlSql.Orm.Tools.SqlServer.Entities;

public class PhoneNumber : DvlSqlEntityBase<int>
{
    public string Value { get; set; }
    public bool IsDefault { get; set; }
    public bool ForWork { get; set; }
    [ForeignKey(typeof(Person))]
    public int PersonId { get; set; }

    [ForeignKey(typeof(Address))]
    public int? AddressId { get; set; }


    public Person? Person { get; set; }
    public Address? Address { get; set; }

    [RemoveCascade]
    public List<PhoneNumberHistory> PhoneNumberHistories { get; set; } = new();
}
