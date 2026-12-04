using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopRangeWeight
{
    public long IdRangeWeight { get; set; }

    public long IdCarrier { get; set; }

    public decimal Delimiter1 { get; set; }

    public decimal Delimiter2 { get; set; }
}
