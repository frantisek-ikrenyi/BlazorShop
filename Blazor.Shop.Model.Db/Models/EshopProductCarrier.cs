using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopProductCarrier
{
    public long IdProduct { get; set; }

    public long IdCarrierReference { get; set; }

    public long IdShop { get; set; }
}
