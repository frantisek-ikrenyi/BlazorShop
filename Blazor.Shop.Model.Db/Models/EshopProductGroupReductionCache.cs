using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopProductGroupReductionCache
{
    public long IdProduct { get; set; }

    public long IdGroup { get; set; }

    public decimal Reduction { get; set; }
}
