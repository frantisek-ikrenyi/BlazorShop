using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopSearchIndex
{
    public long IdProduct { get; set; }

    public long IdWord { get; set; }

    public int Weight { get; set; }
}
