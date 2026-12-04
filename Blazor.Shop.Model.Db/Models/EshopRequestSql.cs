using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopRequestSql
{
    public int IdRequestSql { get; set; }

    public string Name { get; set; } = null!;

    public string Sql { get; set; } = null!;
}
