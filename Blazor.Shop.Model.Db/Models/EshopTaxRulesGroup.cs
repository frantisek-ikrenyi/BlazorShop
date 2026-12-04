using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopTaxRulesGroup
{
    public int IdTaxRulesGroup { get; set; }

    public string Name { get; set; } = null!;

    public int Active { get; set; }

    public byte Deleted { get; set; }

    public DateTime DateAdd { get; set; }

    public DateTime DateUpd { get; set; }
}
