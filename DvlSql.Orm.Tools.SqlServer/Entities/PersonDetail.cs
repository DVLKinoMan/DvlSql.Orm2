using System;
using System.Collections.Generic;
using DvlSql.Domain;

namespace DvlSql.Orm.Tools.SqlServer.Entities;

public class PersonDetail : DvlSqlEntityBase<Guid>
{
    public string? MiddleName { get; set; }
    public int Level { get; set; }
    public string? Biography { get; set; }

    [RemoveCascade]
    public List<Person> Persons { get; set; } = new();
}
