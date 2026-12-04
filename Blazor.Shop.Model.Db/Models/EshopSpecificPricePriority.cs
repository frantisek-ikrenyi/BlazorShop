using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopSpecificPricePriority
{
    public int IdSpecificPricePriority { get; set; }

    public int IdProduct { get; set; }

    public string Priority { get; set; } = null!;
}
