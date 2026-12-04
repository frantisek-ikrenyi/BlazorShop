using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopDelivery
{
    public long IdDelivery { get; set; }

    public long? IdShop { get; set; }

    public long? IdShopGroup { get; set; }

    public long IdCarrier { get; set; }

    public long? IdRangePrice { get; set; }

    public long? IdRangeWeight { get; set; }

    public long IdZone { get; set; }

    public decimal Price { get; set; }
}
