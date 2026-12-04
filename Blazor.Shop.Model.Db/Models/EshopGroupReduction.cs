using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopGroupReduction
{
    public int IdGroupReduction { get; set; }

    public long IdGroup { get; set; }

    public long IdCategory { get; set; }

    public decimal Reduction { get; set; }
}
