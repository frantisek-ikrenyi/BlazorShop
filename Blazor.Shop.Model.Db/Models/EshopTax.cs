using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopTax
{
    public long IdTax { get; set; }

    public decimal Rate { get; set; }

    public byte Active { get; set; }

    public byte Deleted { get; set; }
}
